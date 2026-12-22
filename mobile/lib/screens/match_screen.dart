import 'package:flutter/material.dart';
import '../services/api_service.dart';

class MatchScreen extends StatefulWidget {
  @override
  _MatchScreenState createState() => _MatchScreenState();
}

class _MatchScreenState extends State<MatchScreen> {
  late Future<List<dynamic>> _matchesFuture;

  @override
  void initState() {
    super.initState();
    _refresh();
  }

  void _refresh() {
    final userId = ApiService.instance.currentUserId ?? '';
    _matchesFuture = ApiService.instance.searchMatches(userId);
  }

  Future<void> _propose(String receiverId) async {
    final senderId = ApiService.instance.currentUserId;
    if (senderId == null) return;

    try {
      await ApiService.instance.sendProposal({
        'senderId': senderId,
        'receiverId': receiverId,
        'notes': 'Interested in connecting!',
      });
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Proposal Sent!')),
      );
    } catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString().replaceFirst('Exception: ', ''))),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text('Suggested Matches')),
      body: FutureBuilder<List<dynamic>>(
        future: _matchesFuture,
        builder: (context, snapshot) {
          if (snapshot.connectionState == ConnectionState.waiting) {
            return Center(child: CircularProgressIndicator());
          }
          if (snapshot.hasError) {
            return Center(child: Text('Error: ${snapshot.error}'));
          }

          final matches = snapshot.data ?? [];
          if (matches.isEmpty) {
            return Center(
              child: Padding(
                padding: EdgeInsets.all(24),
                child: Text(
                  'No matches found. Complete your profile and partner preferences first.',
                  textAlign: TextAlign.center,
                ),
              ),
            );
          }

          return ListView.builder(
            itemCount: matches.length,
            itemBuilder: (context, index) {
              final match = matches[index] as Map<String, dynamic>;
              final name = match['fullName'] ?? 'Candidate';
              final score = match['matchScore'];
              final gunas = match['horoscopeMatchScore'];
              final religion = match['religion'] ?? 'N/A';
              final education = match['education'] ?? 'N/A';
              final city = match['city'] ?? '';
              final receiverId = match['userId'] as String;

              return Card(
                margin: EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                child: ListTile(
                  title: Text('$name ${score != null ? '($score% Match)' : ''}'),
                  subtitle: Text(
                    'Religion: $religion · Edu: $education ${city.isNotEmpty ? '· $city' : ''}'
                    '${gunas != null ? '\nGunas: $gunas/36' : ''}',
                  ),
                  isThreeLine: gunas != null,
                  trailing: ElevatedButton(
                    onPressed: () => _propose(receiverId),
                    child: Text('Propose'),
                  ),
                ),
              );
            },
          );
        },
      ),
    );
  }
}
