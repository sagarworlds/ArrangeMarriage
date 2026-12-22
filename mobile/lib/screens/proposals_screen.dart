import 'package:flutter/material.dart';
import '../services/api_service.dart';

class ProposalsScreen extends StatefulWidget {
  @override
  _ProposalsScreenState createState() => _ProposalsScreenState();
}

class _ProposalsScreenState extends State<ProposalsScreen> {
  late Future<List<dynamic>> _proposalsFuture;

  @override
  void initState() {
    super.initState();
    _load();
  }

  void _load() {
    final userId = ApiService.instance.currentUserId ?? '';
    _proposalsFuture = ApiService.instance.getUserProposals(userId);
  }

  Future<void> _respond(String proposalId, int status) async {
    try {
      await ApiService.instance.updateProposalStatus(proposalId, status);
      setState(() => _load());
    } catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString().replaceFirst('Exception: ', ''))),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    final myId = (ApiService.instance.currentUserId ?? '').toLowerCase();

    return Scaffold(
      appBar: AppBar(title: Text('My Proposals')),
      body: FutureBuilder<List<dynamic>>(
        future: _proposalsFuture,
        builder: (context, snapshot) {
          if (snapshot.connectionState == ConnectionState.waiting) {
            return Center(child: CircularProgressIndicator());
          }
          if (snapshot.hasError) {
            return Center(child: Text('Error: ${snapshot.error}'));
          }

          final proposals = snapshot.data ?? [];
          if (proposals.isEmpty) {
            return Center(child: Text('No proposals yet.'));
          }

          return ListView.builder(
            itemCount: proposals.length,
            itemBuilder: (context, index) {
              final p = proposals[index] as Map<String, dynamic>;
              final isReceiver = (p['receiverId'] as String).toLowerCase() == myId;
              final status = p['status'];
              final canAct = isReceiver &&
                  status != ProposalStatus.meetingArranged &&
                  status != ProposalStatus.finalized;

              return Card(
                margin: EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                child: ListTile(
                  title: Text('${isReceiver ? 'Received' : 'Sent'} · ${ProposalStatus.label(status)}'),
                  subtitle: Text(p['notes'] ?? 'No notes'),
                  trailing: canAct
                      ? Row(
                          mainAxisSize: MainAxisSize.min,
                          children: [
                            TextButton(
                              onPressed: () => _respond(p['proposalId'] as String, ProposalStatus.accepted),
                              child: Text('Accept'),
                            ),
                            TextButton(
                              onPressed: () => _respond(p['proposalId'] as String, ProposalStatus.rejected),
                              child: Text('Reject'),
                            ),
                          ],
                        )
                      : null,
                ),
              );
            },
          );
        },
      ),
    );
  }
}
