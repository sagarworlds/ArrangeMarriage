import 'package:flutter/material.dart';
import '../services/api_service.dart';

class RegisterScreen extends StatefulWidget {
  @override
  _RegisterScreenState createState() => _RegisterScreenState();
}

class _RegisterScreenState extends State<RegisterScreen> {
  final _usernameController = TextEditingController();
  final _emailController = TextEditingController();
  final _phoneController = TextEditingController();
  final _passwordController = TextEditingController();
  int _role = UserRole.bride;
  bool _isLoading = false;
  String? _error;

  Future<void> _register() async {
    setState(() {
      _isLoading = true;
      _error = null;
    });

    try {
      final response = await ApiService.instance.registerUser({
        'username': _usernameController.text.trim(),
        'email': _emailController.text.trim(),
        'phoneNumber': _phoneController.text.trim(),
        'password': _passwordController.text,
        'role': _role,
      });

      if (!mounted) return;
      if (response.statusCode == 200) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Registration successful! Please sign in.')),
        );
        Navigator.pop(context);
      } else {
        setState(() {
          _error = response.body.isNotEmpty ? response.body : 'Registration failed';
        });
      }
    } catch (e) {
      if (!mounted) return;
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _isLoading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text('Register')),
      body: SingleChildScrollView(
        padding: EdgeInsets.all(16.0),
        child: Column(
          children: [
            if (_error != null)
              Padding(
                padding: EdgeInsets.only(bottom: 12),
                child: Text(_error!, style: TextStyle(color: Colors.red)),
              ),
            TextField(controller: _usernameController, decoration: InputDecoration(labelText: 'Username')),
            TextField(controller: _emailController, decoration: InputDecoration(labelText: 'Email')),
            TextField(controller: _phoneController, decoration: InputDecoration(labelText: 'Phone Number')),
            TextField(
              controller: _passwordController,
              decoration: InputDecoration(labelText: 'Password (min 8 chars)'),
              obscureText: true,
            ),
            DropdownButtonFormField<int>(
              value: _role,
              decoration: InputDecoration(labelText: 'Role'),
              items: [
                DropdownMenuItem(value: UserRole.bride, child: Text('Bride')),
                DropdownMenuItem(value: UserRole.groom, child: Text('Groom')),
                DropdownMenuItem(value: UserRole.family, child: Text('Family')),
              ],
              onChanged: (value) => setState(() => _role = value ?? UserRole.bride),
            ),
            SizedBox(height: 20),
            ElevatedButton(
              onPressed: _isLoading ? null : _register,
              child: Text(_isLoading ? 'Creating Account...' : 'Register'),
            ),
          ],
        ),
      ),
    );
  }
}
