import 'package:flutter/material.dart';
import '../services/api_service.dart';

class PaymentsScreen extends StatefulWidget {
  @override
  _PaymentsScreenState createState() => _PaymentsScreenState();
}

class _PaymentsScreenState extends State<PaymentsScreen> {
  late Future<List<dynamic>> _paymentsFuture;

  @override
  void initState() {
    super.initState();
    _load();
  }

  void _load() {
    final userId = ApiService.instance.currentUserId ?? '';
    _paymentsFuture = ApiService.instance.getUserPayments(userId);
  }

  Future<void> _submitPayment() async {
    final userId = ApiService.instance.currentUserId;
    if (userId == null) return;

    try {
      await ApiService.instance.processPayment({
        'userId': userId,
        'amount': 5000.0,
        'type': PaymentType.upi,
        'feeType': 'Membership',
      });
      setState(() => _load());
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Payment submitted (Pending verification).')),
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
      appBar: AppBar(
        title: Text('My Payments'),
        actions: [
          IconButton(icon: Icon(Icons.add), onPressed: _submitPayment),
        ],
      ),
      body: FutureBuilder<List<dynamic>>(
        future: _paymentsFuture,
        builder: (context, snapshot) {
          if (snapshot.connectionState == ConnectionState.waiting) {
            return Center(child: CircularProgressIndicator());
          }
          if (snapshot.hasError) {
            return Center(child: Text('Error: ${snapshot.error}'));
          }

          final payments = snapshot.data ?? [];
          if (payments.isEmpty) {
            return Center(child: Text('No payment records found.'));
          }

          return ListView.builder(
            itemCount: payments.length,
            itemBuilder: (context, index) {
              final p = payments[index] as Map<String, dynamic>;
              return ListTile(
                title: Text('₹${p['amount']} (${PaymentType.label(p['type'])})'),
                subtitle: Text(p['feeType'] ?? 'Fee'),
                trailing: Text(PaymentStatus.label(p['status'])),
              );
            },
          );
        },
      ),
    );
  }
}
