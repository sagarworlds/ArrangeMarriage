import 'package:flutter/material.dart';
import '../services/api_service.dart';
import 'login_screen.dart';
import 'match_screen.dart';
import 'payments_screen.dart';
import 'profile_screen.dart';
import 'proposals_screen.dart';

class DashboardScreen extends StatelessWidget {
  @override
  Widget build(BuildContext context) {
    final user = ApiService.instance.currentUser;
    final username = user?['username'] ?? 'Member';

    return Scaffold(
      appBar: AppBar(
        title: Text('Welcome, $username'),
        actions: [
          IconButton(
            icon: Icon(Icons.logout),
            onPressed: () {
              ApiService.instance.logout();
              Navigator.pushReplacement(
                context,
                MaterialPageRoute(builder: (context) => LoginScreen()),
              );
            },
          ),
        ],
      ),
      body: GridView.count(
        crossAxisCount: 2,
        padding: EdgeInsets.all(16),
        children: [
          _buildMenuCard(context, 'Find Matches', Icons.search, MatchScreen()),
          _buildMenuCard(context, 'My Profile', Icons.person, ProfileScreen()),
          _buildMenuCard(context, 'Proposals', Icons.mail, ProposalsScreen()),
          _buildMenuCard(context, 'Payments', Icons.payment, PaymentsScreen()),
        ],
      ),
    );
  }

  Widget _buildMenuCard(BuildContext context, String title, IconData icon, Widget screen) {
    return Card(
      child: InkWell(
        onTap: () {
          Navigator.push(context, MaterialPageRoute(builder: (context) => screen));
        },
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            Icon(icon, size: 50, color: Colors.red),
            SizedBox(height: 10),
            Text(title, style: TextStyle(fontWeight: FontWeight.bold)),
          ],
        ),
      ),
    );
  }
}
