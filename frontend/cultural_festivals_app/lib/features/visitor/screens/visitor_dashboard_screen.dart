import 'dart:convert';
import 'package:flutter/material.dart';
import '../../../core/theme/app_theme.dart';
import '../models/visitor_models.dart';
import '../services/visitor_api_service.dart';

class VisitorDashboardScreen extends StatefulWidget {
  final String accessToken;

  const VisitorDashboardScreen({super.key, required this.accessToken});

  @override
  State<VisitorDashboardScreen> createState() => _VisitorDashboardScreenState();
}

class _VisitorDashboardScreenState extends State<VisitorDashboardScreen> {
  late final VisitorApiService _api;
  List<BookingModel> _bookings = [];
  VisitorProfileModel? _profile;
  bool _loading = true;
  String? _error;

  @override
  void initState() {
    super.initState();
    _api = VisitorApiService(accessToken: widget.accessToken);
    _loadData();
  }

  Future<void> _loadData() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final bookings = await _api.getMyBookings();
      final profile = await _api.getMyProfile();
      setState(() {
        _bookings = bookings;
        _profile = profile;
        _loading = false;
      });
    } catch (e) {
      setState(() {
        _error = e.toString();
        _loading = false;
      });
    }
  }

  void _showQrTicket(BookingModel booking) {
    showDialog<void>(
      context: context,
      builder: (ctx) => AlertDialog(
        title: Text('Ticket • ${booking.bookingReference}'),
        content: SingleChildScrollView(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              Text(booking.festivalName, style: const TextStyle(fontWeight: FontWeight.w700)),
              Text('${booking.city}, ${booking.country} • ${booking.startDate}'),
              const SizedBox(height: 16),
              if (booking.qrCodeData != null && booking.qrCodeData!.isNotEmpty)
                Image.memory(
                  base64Decode(booking.qrCodeData!),
                  width: 180,
                  height: 180,
                )
              else
                const Icon(Icons.qr_code_2, size: 120, color: AppTheme.textMuted),
              const SizedBox(height: 12),
              ...booking.attendees.map((a) => Text('${a.fullName} — ${a.ticketCode}')),
            ],
          ),
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(ctx), child: const Text('Close')),
        ],
      ),
    );
  }

  Future<void> _showReviewDialog(BookingModel booking) async {
    int rating = 5;
    final commentController = TextEditingController();

    final submitted = await showDialog<bool>(
      context: context,
      builder: (ctx) => StatefulBuilder(
        builder: (ctx, setDialogState) => AlertDialog(
          title: Text('Review ${booking.festivalName}'),
          content: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              DropdownButton<int>(
                value: rating,
                items: [5, 4, 3, 2, 1]
                    .map((r) => DropdownMenuItem(value: r, child: Text('$r Stars')))
                    .toList(),
                onChanged: (v) => setDialogState(() => rating = v ?? 5),
              ),
              const SizedBox(height: 8),
              TextField(
                controller: commentController,
                maxLines: 3,
                decoration: const InputDecoration(labelText: 'Share your cultural experience'),
              ),
            ],
          ),
          actions: [
            TextButton(onPressed: () => Navigator.pop(ctx, false), child: const Text('Cancel')),
            FilledButton(onPressed: () => Navigator.pop(ctx, true), child: const Text('Submit')),
          ],
        ),
      ),
    );

    if (submitted == true) {
      await _api.submitReview(booking.id, rating, commentController.text);
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Thank you for your review!')));
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('My Trips & Tickets', style: TextStyle(fontWeight: FontWeight.w800)),
        actions: [IconButton(onPressed: _loadData, icon: const Icon(Icons.refresh))],
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text('Error: $_error'))
              : DefaultTabController(
                  length: 2,
                  child: Column(
                    children: [
                      const TabBar(tabs: [Tab(text: 'My Bookings'), Tab(text: 'Profile')]),
                      Expanded(
                        child: TabBarView(
                          children: [_buildBookingsTab(), _buildProfileTab()],
                        ),
                      ),
                    ],
                  ),
                ),
    );
  }

  Widget _buildBookingsTab() {
    if (_bookings.isEmpty) {
      return const Center(child: Text('You have no bookings yet. Explore festivals to book!'));
    }

    return ListView.separated(
      padding: const EdgeInsets.all(16),
      itemCount: _bookings.length,
      separatorBuilder: (context, index) => const SizedBox(height: 10),
      itemBuilder: (context, index) {
        final b = _bookings[index];
        return Card(
          child: Padding(
            padding: const EdgeInsets.all(14),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    Text(b.bookingReference, style: const TextStyle(fontWeight: FontWeight.w800)),
                    Chip(label: Text(b.status)),
                  ],
                ),
                Text(b.festivalName, style: const TextStyle(fontSize: 16, fontWeight: FontWeight.w700)),
                Text('${b.city}, ${b.country} • ${b.startDate} • ${b.participantCount} guest(s)'),
                Text('${b.currency} ${b.totalAmount.toStringAsFixed(2)}',
                    style: const TextStyle(color: AppTheme.primaryCoral, fontWeight: FontWeight.w700)),
                const SizedBox(height: 10),
                Wrap(
                  spacing: 8,
                  children: [
                    if (b.status == 'Confirmed')
                      FilledButton.icon(
                        onPressed: () => _showQrTicket(b),
                        icon: const Icon(Icons.qr_code_2),
                        label: const Text('QR Ticket'),
                      ),
                    if (b.status == 'Confirmed' || b.status == 'Completed')
                      OutlinedButton.icon(
                        onPressed: () => _showReviewDialog(b),
                        icon: const Icon(Icons.star_outline),
                        label: const Text('Review'),
                      ),
                    if (b.status == 'PendingPayment' || b.status == 'Confirmed')
                      TextButton(
                        onPressed: () async {
                          await _api.cancelBooking(b.id, 'Cancelled by visitor');
                          await _loadData();
                        },
                        child: const Text('Cancel'),
                      ),
                  ],
                ),
              ],
            ),
          ),
        );
      },
    );
  }

  Widget _buildProfileTab() {
    final p = _profile;
    if (p == null) return const SizedBox.shrink();

    return ListView(
      padding: const EdgeInsets.all(16),
      children: [
        Card(
          child: ListTile(
            title: Text('${p.firstName} ${p.lastName}', style: const TextStyle(fontWeight: FontWeight.w700)),
            subtitle: Text('${p.email}\nCurrency: ${p.preferredCurrency} • Nationality: ${p.nationality ?? 'Not set'}'),
          ),
        ),
      ],
    );
  }
}
