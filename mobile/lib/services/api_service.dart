import 'dart:convert';
import 'package:http/http.dart' as http;

class UserRole {
  static const int admin = 0;
  static const int bride = 1;
  static const int groom = 2;
  static const int staff = 3;
  static const int family = 4;

  static String label(dynamic value) {
    if (value is String) return value;
    switch (value) {
      case admin:
        return 'Admin';
      case bride:
        return 'Bride';
      case groom:
        return 'Groom';
      case staff:
        return 'Staff';
      case family:
        return 'Family';
      default:
        return 'Member';
    }
  }

  static bool isStaff(dynamic value) {
    return value == admin || value == staff || value == 'Admin' || value == 'Staff';
  }
}

class ProposalStatus {
  static const int sent = 0;
  static const int viewed = 1;
  static const int accepted = 2;
  static const int rejected = 3;
  static const int meetingArranged = 4;
  static const int finalized = 5;

  static String label(dynamic value) {
    if (value is String) return value;
    switch (value) {
      case sent:
        return 'Sent';
      case viewed:
        return 'Viewed';
      case accepted:
        return 'Accepted';
      case rejected:
        return 'Rejected';
      case meetingArranged:
        return 'Meeting Arranged';
      case finalized:
        return 'Finalized';
      default:
        return 'Unknown';
    }
  }
}

class PaymentType {
  static const int upi = 0;
  static const int card = 1;
  static const int netBanking = 2;
  static const int cash = 3;

  static String label(dynamic value) {
    if (value is String) return value;
    switch (value) {
      case upi:
        return 'UPI';
      case card:
        return 'Card';
      case netBanking:
        return 'NetBanking';
      case cash:
        return 'Cash';
      default:
        return 'Unknown';
    }
  }
}

class PaymentStatus {
  static const int paid = 0;
  static const int pending = 1;
  static const int overdue = 2;
  static const int refunded = 3;

  static String label(dynamic value) {
    if (value is String) return value;
    switch (value) {
      case paid:
        return 'Paid';
      case pending:
        return 'Pending';
      case overdue:
        return 'Overdue';
      case refunded:
        return 'Refunded';
      default:
        return 'Unknown';
    }
  }
}

class ApiService {
  ApiService({String? baseUrl}) : baseUrl = baseUrl ?? 'http://localhost:5000/api';

  static final ApiService instance = ApiService();

  final String baseUrl;
  String? _token;
  Map<String, dynamic>? _currentUser;

  String? get token => _token;
  Map<String, dynamic>? get currentUser => _currentUser;
  String? get currentUserId => _currentUser?['userId'] as String?;

  Map<String, String> _headers({bool json = true}) {
    final headers = <String, String>{};
    if (json) headers['Content-Type'] = 'application/json';
    if (_token != null && _token!.isNotEmpty) {
      headers['Authorization'] = 'Bearer $_token';
    }
    return headers;
  }

  void logout() {
    _token = null;
    _currentUser = null;
  }

  Future<Map<String, dynamic>> login(String email, String password) async {
    final response = await http.post(
      Uri.parse('$baseUrl/user/login'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({'email': email, 'password': password}),
    );

    if (response.statusCode != 200) {
      throw Exception(response.body.isNotEmpty ? response.body : 'Invalid email or password');
    }

    final data = jsonDecode(response.body) as Map<String, dynamic>;
    _token = data['token'] as String?;
    _currentUser = data['user'] as Map<String, dynamic>?;
    return data;
  }

  Future<http.Response> registerUser(Map<String, dynamic> user) async {
    return await http.post(
      Uri.parse('$baseUrl/user/register'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode(user),
    );
  }

  Future<Map<String, dynamic>?> getProfile(String userId) async {
    final response = await http.get(
      Uri.parse('$baseUrl/profile/user/$userId'),
      headers: _headers(json: false),
    );
    if (response.statusCode == 404) return null;
    if (response.statusCode != 200) {
      throw Exception('Failed to load profile (${response.statusCode})');
    }
    return jsonDecode(response.body) as Map<String, dynamic>;
  }

  Future<void> saveProfile(Map<String, dynamic> profile, {required bool isNew}) async {
    final uri = Uri.parse('$baseUrl/profile');
    final response = isNew
        ? await http.post(uri, headers: _headers(), body: jsonEncode(profile))
        : await http.put(uri, headers: _headers(), body: jsonEncode(profile));

    if (response.statusCode != 200) {
      throw Exception(response.body.isNotEmpty ? response.body : 'Failed to save profile');
    }
  }

  Future<List<dynamic>> searchMatches(String userId) async {
    final response = await http.get(
      Uri.parse('$baseUrl/matchmaking/search/$userId'),
      headers: _headers(json: false),
    );
    if (response.statusCode != 200) {
      throw Exception('Failed to load matches (${response.statusCode})');
    }
    return jsonDecode(response.body) as List<dynamic>;
  }

  Future<void> sendProposal(Map<String, dynamic> proposal) async {
    final response = await http.post(
      Uri.parse('$baseUrl/matchmaking/propose'),
      headers: _headers(),
      body: jsonEncode(proposal),
    );
    if (response.statusCode != 200) {
      throw Exception(response.body.isNotEmpty ? response.body : 'Failed to send proposal');
    }
  }

  Future<List<dynamic>> getUserProposals(String userId) async {
    final response = await http.get(
      Uri.parse('$baseUrl/matchmaking/user/$userId'),
      headers: _headers(json: false),
    );
    if (response.statusCode != 200) {
      throw Exception('Failed to load proposals (${response.statusCode})');
    }
    return jsonDecode(response.body) as List<dynamic>;
  }

  Future<void> updateProposalStatus(String proposalId, int status) async {
    final response = await http.put(
      Uri.parse('$baseUrl/matchmaking/status'),
      headers: _headers(),
      body: jsonEncode({'proposalId': proposalId, 'status': status}),
    );
    if (response.statusCode != 200) {
      throw Exception(response.body.isNotEmpty ? response.body : 'Failed to update proposal');
    }
  }

  Future<List<dynamic>> getUserPayments(String userId) async {
    final response = await http.get(
      Uri.parse('$baseUrl/payment/user/$userId'),
      headers: _headers(json: false),
    );
    if (response.statusCode != 200) {
      throw Exception('Failed to load payments (${response.statusCode})');
    }
    return jsonDecode(response.body) as List<dynamic>;
  }

  Future<void> processPayment(Map<String, dynamic> payment) async {
    final response = await http.post(
      Uri.parse('$baseUrl/payment/process'),
      headers: _headers(),
      body: jsonEncode(payment),
    );
    if (response.statusCode != 200) {
      throw Exception(response.body.isNotEmpty ? response.body : 'Failed to process payment');
    }
  }

  Future<Map<String, dynamic>> getAdminOverview() async {
    final response = await http.get(
      Uri.parse('$baseUrl/admin/overview'),
      headers: _headers(json: false),
    );
    if (response.statusCode != 200) {
      throw Exception('Failed to load overview (${response.statusCode})');
    }
    return jsonDecode(response.body) as Map<String, dynamic>;
  }

  Future<List<dynamic>> getUnverifiedUsers() async {
    final response = await http.get(
      Uri.parse('$baseUrl/user/unverified'),
      headers: _headers(json: false),
    );
    if (response.statusCode != 200) {
      throw Exception('Failed to load unverified users (${response.statusCode})');
    }
    return jsonDecode(response.body) as List<dynamic>;
  }

  Future<void> verifyUser(String userId) async {
    final response = await http.put(
      Uri.parse('$baseUrl/user/verify/$userId'),
      headers: _headers(json: false),
    );
    if (response.statusCode != 200) {
      throw Exception('Failed to verify user (${response.statusCode})');
    }
  }

  Future<List<dynamic>> getAllProposals() async {
    final response = await http.get(
      Uri.parse('$baseUrl/admin/proposals'),
      headers: _headers(json: false),
    );
    if (response.statusCode != 200) {
      throw Exception('Failed to load proposals (${response.statusCode})');
    }
    return jsonDecode(response.body) as List<dynamic>;
  }
}
