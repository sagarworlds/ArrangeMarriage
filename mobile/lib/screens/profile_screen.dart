import 'package:flutter/material.dart';
import '../services/api_service.dart';

class ProfileScreen extends StatefulWidget {
  @override
  _ProfileScreenState createState() => _ProfileScreenState();
}

class _ProfileScreenState extends State<ProfileScreen> {
  final _nameController = TextEditingController();
  final _dobController = TextEditingController(text: '1996-01-01');
  final _religionController = TextEditingController();
  final _educationController = TextEditingController();
  final _cityController = TextEditingController();

  String _gender = 'Female';
  bool _isNew = true;
  bool _isLoading = true;
  bool _isSaving = false;

  @override
  void initState() {
    super.initState();
    _loadProfile();
  }

  Future<void> _loadProfile() async {
    final userId = ApiService.instance.currentUserId;
    if (userId == null) {
      setState(() => _isLoading = false);
      return;
    }

    try {
      final profile = await ApiService.instance.getProfile(userId);
      if (profile != null && mounted) {
        _isNew = false;
        _nameController.text = (profile['fullName'] ?? '') as String;
        _gender = (profile['gender'] ?? 'Female') as String;
        final dobRaw = (profile['dob'] ?? '') as String;
        _dobController.text = dobRaw.length >= 10 ? dobRaw.substring(0, 10) : dobRaw;
        _religionController.text = (profile['religion'] ?? '') as String;
        _educationController.text = (profile['education'] ?? '') as String;
        _cityController.text = (profile['city'] ?? '') as String;
      }
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Could not load profile: $e')),
        );
      }
    } finally {
      if (mounted) setState(() => _isLoading = false);
    }
  }

  Future<void> _saveProfile() async {
    final userId = ApiService.instance.currentUserId;
    if (userId == null) return;

    setState(() => _isSaving = true);
    try {
      await ApiService.instance.saveProfile(
        {
          'userId': userId,
          'fullName': _nameController.text.trim(),
          'gender': _gender,
          'dob': '${_dobController.text.trim()}T00:00:00Z',
          'religion': _religionController.text.trim(),
          'education': _educationController.text.trim(),
          'city': _cityController.text.trim(),
        },
        isNew: _isNew,
      );
      _isNew = false;
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Profile saved successfully!')),
      );
    } catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString().replaceFirst('Exception: ', ''))),
      );
    } finally {
      if (mounted) setState(() => _isSaving = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text('My Profile')),
      body: _isLoading
          ? Center(child: CircularProgressIndicator())
          : SingleChildScrollView(
              padding: EdgeInsets.all(16.0),
              child: Column(
                children: [
                  TextField(controller: _nameController, decoration: InputDecoration(labelText: 'Full Name')),
                  DropdownButtonFormField<String>(
                    value: _gender,
                    decoration: InputDecoration(labelText: 'Gender'),
                    items: ['Female', 'Male']
                        .map((g) => DropdownMenuItem(value: g, child: Text(g)))
                        .toList(),
                    onChanged: (val) => setState(() => _gender = val ?? 'Female'),
                  ),
                  TextField(controller: _dobController, decoration: InputDecoration(labelText: 'DOB (YYYY-MM-DD)')),
                  TextField(controller: _religionController, decoration: InputDecoration(labelText: 'Religion')),
                  TextField(controller: _educationController, decoration: InputDecoration(labelText: 'Education')),
                  TextField(controller: _cityController, decoration: InputDecoration(labelText: 'City')),
                  SizedBox(height: 20),
                  ElevatedButton(
                    onPressed: _isSaving ? null : _saveProfile,
                    child: Text(_isSaving ? 'Saving...' : (_isNew ? 'Create Profile' : 'Update Profile')),
                  ),
                ],
              ),
            ),
    );
  }
}
