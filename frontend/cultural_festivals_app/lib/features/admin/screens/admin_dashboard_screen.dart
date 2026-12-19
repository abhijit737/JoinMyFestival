import 'package:flutter/material.dart';
import '../../../core/theme/app_theme.dart';
import '../models/admin_models.dart';
import '../services/admin_api_service.dart';

class AdminDashboardScreen extends StatefulWidget {
  final String accessToken;

  const AdminDashboardScreen({super.key, required this.accessToken});

  @override
  State<AdminDashboardScreen> createState() => _AdminDashboardScreenState();
}

class _AdminDashboardScreenState extends State<AdminDashboardScreen> {
  late final AdminApiService _api;
  AdminOverviewModel? _overview;
  List<AdminUserModel> _users = [];
  bool _loading = true;
  String? _error;

  @override
  void initState() {
    super.initState();
    _api = AdminApiService(accessToken: widget.accessToken);
    _loadData();
  }

  Future<void> _loadData() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final overview = await _api.getOverview();
      final users = await _api.getUsers();
      setState(() {
        _overview = overview;
        _users = users;
        _loading = false;
      });
    } catch (e) {
      setState(() {
        _error = e.toString();
        _loading = false;
      });
    }
  }

  Future<void> _showCommissionDialog() async {
    final controller = TextEditingController(
      text: (_overview?.currentCommissionPercent ?? 10).toStringAsFixed(2),
    );
    final updated = await showDialog<double>(
      context: context,
      builder: (ctx) => AlertDialog(
        title: const Text('Configure Platform Commission (%)'),
        content: TextField(
          controller: controller,
          keyboardType: TextInputType.number,
          decoration: const InputDecoration(labelText: 'Commission Percentage (0 - 100)'),
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(ctx), child: const Text('Cancel')),
          FilledButton(
            onPressed: () => Navigator.pop(ctx, double.tryParse(controller.text)),
            child: const Text('Save'),
          ),
        ],
      ),
    );

    if (updated != null) {
      await _api.updateCommission(updated);
      await _loadData();
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Super Admin Console', style: TextStyle(fontWeight: FontWeight.w800)),
        actions: [
          IconButton(onPressed: _loadData, icon: const Icon(Icons.refresh)),
        ],
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text('Error: $_error'))
              : DefaultTabController(
                  length: 2,
                  child: Column(
                    children: [
                      if (_overview != null) _buildKpiGrid(_overview!),
                      const TabBar(
                        tabs: [
                          Tab(text: 'Users & Accounts'),
                          Tab(text: 'Platform Controls'),
                        ],
                      ),
                      Expanded(
                        child: TabBarView(
                          children: [
                            _buildUsersList(),
                            _buildControlsTab(),
                          ],
                        ),
                      ),
                    ],
                  ),
                ),
    );
  }

  Widget _buildKpiGrid(AdminOverviewModel o) {
    final cards = [
      ('Platform Revenue', '\$${o.totalPlatformRevenue.toStringAsFixed(2)}', Icons.account_balance_wallet),
      ('Gross Volume', '\$${o.grossBookingVolume.toStringAsFixed(2)}', Icons.trending_up),
      ('Pending Hosts', '${o.pendingHostApprovals}', Icons.verified_user_outlined),
      ('Pending Festivals', '${o.pendingFestivalApprovals}', Icons.festival_outlined),
      ('Confirmed Bookings', '${o.confirmedBookings}', Icons.confirmation_num_outlined),
      ('Commission Rate', '${o.currentCommissionPercent.toStringAsFixed(1)}%', Icons.percent),
    ];

    return Padding(
      padding: const EdgeInsets.all(16),
      child: Wrap(
        spacing: 12,
        runSpacing: 12,
        children: cards.map((c) {
          return SizedBox(
            width: 190,
            child: Card(
              child: Padding(
                padding: const EdgeInsets.all(14),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Icon(c.$3, color: AppTheme.primaryCoral, size: 22),
                    const SizedBox(height: 8),
                    Text(c.$2, style: const TextStyle(fontSize: 20, fontWeight: FontWeight.w800)),
                    Text(c.$1, style: const TextStyle(color: AppTheme.textMuted, fontSize: 12)),
                  ],
                ),
              ),
            ),
          );
        }).toList(),
      ),
    );
  }

  Widget _buildUsersList() {
    return ListView.separated(
      padding: const EdgeInsets.all(16),
      itemCount: _users.length,
      separatorBuilder: (context, index) => const SizedBox(height: 8),
      itemBuilder: (context, index) {
        final u = _users[index];
        return Card(
          child: ListTile(
            title: Text('${u.fullName} (${u.role})', style: const TextStyle(fontWeight: FontWeight.w700)),
            subtitle: Text(u.email),
            trailing: OutlinedButton(
              onPressed: () async {
                await _api.toggleUserSuspension(
                  u.userId,
                  !u.isSuspended,
                  u.isSuspended ? null : 'Suspended by SuperAdmin',
                );
                await _loadData();
              },
              child: Text(u.isSuspended ? 'Activate' : 'Suspend'),
            ),
          ),
        );
      },
    );
  }

  Widget _buildControlsTab() {
    return ListView(
      padding: const EdgeInsets.all(16),
      children: [
        Card(
          child: ListTile(
            leading: const Icon(Icons.percent, color: AppTheme.primaryCoral),
            title: const Text('Platform Commission Rate'),
            subtitle: Text('Currently ${_overview?.currentCommissionPercent.toStringAsFixed(2) ?? 10}% per booking'),
            trailing: FilledButton(
              onPressed: _showCommissionDialog,
              child: const Text('Update'),
            ),
          ),
        ),
        const SizedBox(height: 12),
        Card(
          child: ListTile(
            leading: const Icon(Icons.gavel_outlined, color: AppTheme.deepIndigo),
            title: const Text('Open Disputes'),
            subtitle: Text('${_overview?.openDisputes ?? 0} dispute(s) awaiting resolution'),
          ),
        ),
        const SizedBox(height: 12),
        Card(
          child: ListTile(
            leading: const Icon(Icons.payments_outlined, color: AppTheme.deepIndigo),
            title: const Text('Pending Host Payouts'),
            subtitle: Text('${_overview?.pendingPayoutRequests ?? 0} payout request(s) queued'),
          ),
        ),
      ],
    );
  }
}
