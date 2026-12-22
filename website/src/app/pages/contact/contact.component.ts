import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-contact',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './contact.component.html',
  styleUrls: ['./contact.component.css'],
})
export class ContactComponent {
  name = '';
  email = '';
  message = '';
  submitted = false;

  submitInquiry(): void {
    if (!this.name.trim() || !this.email.trim() || !this.message.trim()) return;
    this.submitted = true;
    this.name = '';
    this.email = '';
    this.message = '';
  }
}
