import { Component, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import * as signalR from '@microsoft/signalr';
import { ApiService, extractApiError } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { ChatMessage } from '../../models/api-models';
import { environment } from '../../../environments/environment';

interface ChatContact {
  id: string;
  name: string;
  lastMsg: string;
  timestamp: string;
  unread: boolean;
}

interface DisplayMessage {
  sender: 'Me' | 'Other';
  text: string;
  time: string;
}

@Component({
  selector: 'app-messages',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './messages.component.html',
  styleUrls: ['./messages.component.css'],
})
export class MessagesComponent implements OnInit, OnDestroy {
  myUserId = '';
  chats: ChatContact[] = [];
  selectedChat: ChatContact | null = null;
  newPartnerId = '';
  messageText = '';
  messages: DisplayMessage[] = [];
  connectionError = '';
  isConnected = false;

  private hubConnection?: signalR.HubConnection;

  constructor(private apiService: ApiService, private authService: AuthService) {}

  ngOnInit(): void {
    const userId = this.authService.getUserId();
    if (!userId) return;
    this.myUserId = userId;

    this.loadContactsFromProposals();
    this.startHubConnection();
  }

  private loadContactsFromProposals(): void {
    this.apiService.getUserProposals(this.myUserId).subscribe({
      next: (proposals) => {
        const seen = new Set<string>();
        const contacts: ChatContact[] = [];

        for (const p of proposals) {
          const partnerId =
            p.senderId.toLowerCase() === this.myUserId.toLowerCase() ? p.receiverId : p.senderId;
          const key = partnerId.toLowerCase();
          if (key === this.myUserId.toLowerCase() || seen.has(key)) continue;
          seen.add(key);

          contacts.push({
            id: partnerId,
            name: `Member ${partnerId.slice(0, 8)}`,
            lastMsg: p.notes || 'Proposal conversation',
            timestamp: '',
            unread: false,
          });
        }
        this.chats = contacts;
      },
      error: () => {
        // User can still open a conversation manually via partner User ID
      },
    });
  }

  private startHubConnection(): void {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(environment.hubUrl, {
        accessTokenFactory: () => this.authService.getToken() ?? '',
      })
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Warning)
      .build();

    this.hubConnection.on('ReceiveMessage', (message: ChatMessage) => {
      const me = this.myUserId.toLowerCase();
      const sender = message.senderId.toLowerCase();
      const receiver = message.receiverId.toLowerCase();
      const partnerId = sender === me ? message.receiverId : message.senderId;

      this.ensureContact(partnerId, message.content);

      if (
        this.selectedChat &&
        (sender === this.selectedChat.id.toLowerCase() ||
          receiver === this.selectedChat.id.toLowerCase())
      ) {
        this.messages.push({
          sender: sender === me ? 'Me' : 'Other',
          text: message.content,
          time: this.formatTime(message.createdAt),
        });
      }
    });

    this.hubConnection
      .start()
      .then(() => {
        this.isConnected = true;
        this.connectionError = '';
      })
      .catch(() => {
        this.isConnected = false;
        this.connectionError = 'Could not connect to live chat server.';
      });
  }

  private ensureContact(partnerId: string, lastMsg: string): void {
    const existing = this.chats.find((c) => c.id.toLowerCase() === partnerId.toLowerCase());
    if (existing) {
      existing.lastMsg = lastMsg;
      existing.timestamp = 'Now';
      if (!this.selectedChat || this.selectedChat.id.toLowerCase() !== partnerId.toLowerCase()) {
        existing.unread = true;
      }
      return;
    }

    this.chats = [
      {
        id: partnerId,
        name: `Member ${partnerId.slice(0, 8)}`,
        lastMsg,
        timestamp: 'Now',
        unread: false,
      },
      ...this.chats,
    ];
  }

  openConversationById(): void {
    const trimmed = this.newPartnerId.trim();
    if (!trimmed) return;

    this.ensureContact(trimmed, 'Started conversation');
    const contact = this.chats.find((c) => c.id.toLowerCase() === trimmed.toLowerCase());
    if (contact) {
      this.selectChat(contact);
    }
    this.newPartnerId = '';
  }

  selectChat(chat: ChatContact): void {
    this.selectedChat = chat;
    chat.unread = false;
    this.connectionError = '';

    this.apiService.getChatHistory(this.myUserId, chat.id).subscribe({
      next: (history) => {
        const me = this.myUserId.toLowerCase();
        this.messages = history.map((m) => ({
          sender: m.senderId.toLowerCase() === me ? 'Me' : 'Other',
          text: m.content,
          time: this.formatTime(m.createdAt),
        }));
      },
      error: (err) => {
        this.connectionError = extractApiError(err, 'Failed to load chat history');
      },
    });
  }

  sendMessage(): void {
    const content = this.messageText.trim();
    if (!content || !this.selectedChat || !this.hubConnection) return;

    this.hubConnection
      .invoke('SendMessage', this.selectedChat.id, content)
      .then(() => {
        this.messageText = '';
        this.connectionError = '';
      })
      .catch((err) => {
        this.connectionError = err?.message || 'Failed to send message';
      });
  }

  private formatTime(iso: string): string {
    return new Date(iso).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
  }

  ngOnDestroy(): void {
    this.hubConnection?.stop();
  }
}
