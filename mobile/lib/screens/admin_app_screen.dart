import 'package:flutter/material.dart';
import '../services/api_service.dart';
import 'login_screen.dart';

class AdminAppScreen extends StatefulWidget {
  @override
  _AdminAppScreenState createState() => _AdminAppScreenState();
}

class _AdminAppScreenState extends State<AdminAppScreen> {
  Map<String, dynamic>? _overview;
  List<dynamic> _unverified = [];
  List<dynamic> _proposals = [];
  bool _isLoading = true;
  String? _error;

  @override
  void initState() {
    super.initState();
    _loadAdminData();
  }

  Future<void> _loadAdminData() async {
    setState(() {
      _isLoading = true;
      _error = null;
    });

    try {
      final overview = await ApiService.instance.getAdminOverview();
      final unverified = await ApiService.instance.getUnverifiedUsers();
      final proposals = await ApiService.instance.getAllProposals();
      if (!mounted) return;
      setState(() {
        _overview = overview;
        _unverified = unverified;
        _proposals = proposals;
        _isLoading = false;
      });
    } catch (e) {
      if (!mounted) return;
      setState(() {
        _error = e.toString().replaceFirst('Exception: ', '');
        _isLoading = false;
      });
    }
  }

  Future<void> _verify(String userId) async {
    try {
      await ApiService.instance.verifyUser(userId);
      await _loadAdminData();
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
      appBar: AppBar(
        title: Text('Admin Control Panel'),
        backgroundColor: Colors.blueGrey,
        actions: [
          IconButton(icon: Icon(Icons.refresh), onPressed: _loadAdminData),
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
      body: _isLoading
          ? Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text('Error: $_error'))
              : Padding(
                  padding: EdgeInsets.all(16.0),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text('Overview', style: TextStyle(fontSize: 22, fontWeight: FontWeight.bold)),
                      SizedBox(height: 10),
                      Row(
                        children: [
                          _buildKpiCard('Users', '${_overview?['totalUsers'] ?? 0}'),
                          _buildKpiCard('Revenue', '₹${_overview?['totalRevenue'] ?? 0}'),
                          _buildKpiCard('Marriages', '${_overview?['successfulMarriages'] ?? 0}'),
                        ],
                      ),
                      SizedBox(height: 16),
                      Text('Pending Verifications (${_unverified.length})', style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
                      Expanded(
                        child: ListView.builder(
                          itemCount: _unverified.length,
                          itemBuilder: (context, index) {
                            final u = _unverified[index] as Map<String, dynamic>;
                            return ListTile(
                              title: Text(u['username'] ?? 'User'),
                              subtitle: Text('${u['email']} · ${UserRole.label(u['role'])}'),
                              trailing: ElevatedButton(
                                onPressed: () => _verify(u['userId'] as String),
                                child: Text('Verify'),
                              ),
                            );
                          },
                        ),
                      ),
                      Text('Proposals (${_proposals.length})', style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
                      Expanded(
                        child: ListView.builder(
                          itemCount: _proposals.length,
                          itemBuilder: (context, index) {
                            final p = _proposals[index] as Map<String, dynamic>;
                            return ListTile(
                              title: Text('Proposal ${(p['proposalId'] as String).substring(0, 8)}'),
                              subtitle: Text(p['notes'] ?? ''),
                              trailing: Text(ProposalStatus.label(p['status'])),
                            );
                          },
                        ),
                      ),
                    ],
                  ),
                ),
    );
  }

  Widget _buildKpiCard(String label, String value) {
    return Expanded(
      child: Card(
        child: Padding(
          padding: EdgeInsets.all(14.0),
          child: Column(
            children: [
              Text(label, style: TextStyle(fontSize: 13)),
              Text(value, style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
            ],
          ),
        ),
      ),
    );
  }
}
