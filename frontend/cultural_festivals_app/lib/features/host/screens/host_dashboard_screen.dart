import 'package:flutter/material.dart';
import '../../../core/theme/app_theme.dart';
import '../../discovery/models/discovery_models.dart';
import '../models/host_dashboard_models.dart';
import '../services/host_api_service.dart';

class HostDashboardScreen extends StatefulWidget {
  final String accessToken;

  const HostDashboardScreen({super.key, required this.accessToken});

  @override
  State<HostDashboardScreen> createState() => _HostDashboardScreenState();
}

class _HostDashboardScreenState extends State<HostDashboardScreen> {
  late final HostApiService _api;
  final _ticketController = TextEditingController();
  HostDashboardModel? _dashboard;
  List<FestivalSummaryModel> _festivals = [];
  List<HostPayoutModel> _payouts = [];
  bool _loading = true;
  String? _error;

  @override
  void initState() {
    super.initState();
    _api = HostApiService(accessToken: widget.accessToken);
    _loadData();
  }

  @override
  void dispose() {
    _ticketController.dispose();
    super.dispose();
  }

  Future<void> _loadData() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final dashboard = await _api.getDashboard();
      final festivals = await _api.getMyFestivals();
      final payouts = await _api.getMyPayouts();
      setState(() {
        _dashboard = dashboard;
        _festivals = festivals;
        _payouts = payouts;
        _loading = false;
      });
    } catch (e) {
      setState(() {
        _error = e.toString();
        _loading = false;
      });
    }
  }

  Future<void> _showPayoutDialog() async {
    final amountController = TextEditingController(
      text: (_dashboard?.availableForPayout ?? 0).toStringAsFixed(2),
    );
    final amount = await showDialog<double>(
      context: context,
      builder: (ctx) => AlertDialog(
        title: const Text('Request Payout'),
        content: TextField(
          controller: amountController,
          keyboardType: TextInputType.number,
          decoration: const InputDecoration(labelText: 'Amount (USD)'),
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(ctx), child: const Text('Cancel')),
          FilledButton(
            onPressed: () => Navigator.pop(ctx, double.tryParse(amountController.text)),
            child: const Text('Submit Request'),
          ),
        ],
      ),
    );

    if (amount != null && amount > 0) {
      await _api.requestPayout(amount, 'USD', 1);
      await _loadData();
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Host Studio', style: TextStyle(fontWeight: FontWeight.w800)),
        actions: [
          IconButton(onPressed: _loadData, icon: const Icon(Icons.refresh)),
        ],
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text('Error: $_error'))
              : DefaultTabController(
                  length: 3,
                  child: Column(
                    children: [
                      if (_dashboard != null) _buildKpis(_dashboard!),
                      const TabBar(
                        tabs: [
                          Tab(text: 'My Festivals'),
                          Tab(text: 'Check-In'),
                          Tab(text: 'Payouts'),
                        ],
                      ),
                      Expanded(
                        child: TabBarView(
                          children: [
                            _buildFestivalsTab(),
                            _buildCheckInTab(),
                            _buildPayoutsTab(),
                          ],
                        ),
                      ),
                    ],
                  ),
                ),
    );
  }

  Widget _buildKpis(HostDashboardModel d) {
    final items = [
      ('Total Festivals', '${d.totalFestivals}', Icons.festival),
      ('Active Festivals', '${d.activeFestivals}', Icons.public),
      ('Total Bookings', '${d.totalBookings}', Icons.confirmation_num),
      ('Upcoming Events', '${d.upcomingEvents}', Icons.event_available),
      ('Net Revenue', '\$${d.totalNetEarnings.toStringAsFixed(2)}', Icons.account_balance_wallet),
      ('Pending Payouts', '\$${d.pendingPayouts.toStringAsFixed(2)}', Icons.hourglass_top),
    ];

    return Padding(
      padding: const EdgeInsets.all(16),
      child: Wrap(
        spacing: 12,
        runSpacing: 12,
        children: items.map((item) {
          return SizedBox(
            width: 185,
            child: Card(
              child: Padding(
                padding: const EdgeInsets.all(14),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Icon(item.$3, color: AppTheme.primaryCoral, size: 22),
                    const SizedBox(height: 8),
                    Text(item.$2, style: const TextStyle(fontSize: 20, fontWeight: FontWeight.w800)),
                    Text(item.$1, style: const TextStyle(color: AppTheme.textMuted, fontSize: 12)),
                  ],
                ),
              ),
            ),
          );
        }).toList(),
      ),
    );
  }

  Widget _buildFestivalsTab() {
    if (_festivals.isEmpty) {
      return const Center(child: Text('No festivals created yet.'));
    }
    return ListView.separated(
      padding: const EdgeInsets.all(16),
      itemCount: _festivals.length,
      separatorBuilder: (context, index) => const SizedBox(height: 8),
      itemBuilder: (context, index) {
        final f = _festivals[index];
        return Card(
          child: ListTile(
            title: Text(f.name, style: const TextStyle(fontWeight: FontWeight.w700)),
            subtitle: Text('${f.city}, ${f.country} • ${f.currency} ${f.pricePerPerson.toStringAsFixed(0)}'),
            trailing: Chip(label: Text(f.status)),
          ),
        );
      },
    );
  }

  Widget _buildCheckInTab() {
    return Padding(
      padding: const EdgeInsets.all(24),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          const Text('Visitor Ticket Check-In', style: TextStyle(fontSize: 18, fontWeight: FontWeight.w700)),
          const SizedBox(height: 12),
          TextField(
            controller: _ticketController,
            decoration: const InputDecoration(
              labelText: 'Enter Ticket Code (e.g. TKT-A1B2C3D4E5)',
              prefixIcon: Icon(Icons.qr_code_scanner),
            ),
          ),
          const SizedBox(height: 12),
          FilledButton.icon(
            onPressed: () async {
              await _api.checkInTicket(_ticketController.text.trim());
              _ticketController.clear();
              if (mounted) {
                ScaffoldMessenger.of(context).showSnackBar(
                  const SnackBar(content: Text('Attendee checked in!')),
                );
              }
            },
            style: FilledButton.styleFrom(backgroundColor: AppTheme.primaryCoral),
            icon: const Icon(Icons.check_circle_outline),
            label: const Text('Verify & Check In'),
          ),
        ],
      ),
    );
  }

  Widget _buildPayoutsTab() {
    return Column(
      children: [
        Padding(
          padding: const EdgeInsets.all(16),
          child: Card(
            child: ListTile(
              title: const Text('Available Balance for Payout', style: TextStyle(fontWeight: FontWeight.w700)),
              subtitle: Text(
                'Gross: \$${_dashboard?.grossRevenue.toStringAsFixed(2) ?? '0.00'} • Commission: \$${_dashboard?.totalPlatformCommission.toStringAsFixed(2) ?? '0.00'}',
              ),
              trailing: FilledButton(
                onPressed: (_dashboard?.availableForPayout ?? 0) > 0 ? _showPayoutDialog : null,
                child: const Text('Request Payout'),
              ),
            ),
          ),
        ),
        Expanded(
          child: ListView.separated(
            padding: const EdgeInsets.symmetric(horizontal: 16),
            itemCount: _payouts.length,
            separatorBuilder: (context, index) => const SizedBox(height: 8),
            itemBuilder: (context, index) {
              final p = _payouts[index];
              return Card(
                child: ListTile(
                  title: Text('${p.currency} ${p.requestedAmount.toStringAsFixed(2)}'),
                  subtitle: Text('${p.paymentProvider} • ${p.requestedAt}'),
                  trailing: Chip(label: Text(p.status)),
                ),
              );
            },
          ),
        ),
      ],
    );
  }
}
