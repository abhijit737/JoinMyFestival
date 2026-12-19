class BookingAttendeeModel {
  final String id;
  final String fullName;
  final String ticketCode;
  final bool isCheckedIn;

  const BookingAttendeeModel({
    required this.id,
    required this.fullName,
    required this.ticketCode,
    required this.isCheckedIn,
  });

  factory BookingAttendeeModel.fromJson(Map<String, dynamic> json) {
    return BookingAttendeeModel(
      id: json['id'] as String,
      fullName: json['fullName'] as String,
      ticketCode: json['ticketCode'] as String,
      isCheckedIn: json['isCheckedIn'] as bool,
    );
  }
}

class BookingModel {
  final String id;
  final String bookingReference;
  final String festivalName;
  final String city;
  final String country;
  final String startDate;
  final int participantCount;
  final double totalAmount;
  final String currency;
  final String status;
  final String? qrCodeData;
  final List<BookingAttendeeModel> attendees;

  const BookingModel({
    required this.id,
    required this.bookingReference,
    required this.festivalName,
    required this.city,
    required this.country,
    required this.startDate,
    required this.participantCount,
    required this.totalAmount,
    required this.currency,
    required this.status,
    this.qrCodeData,
    required this.attendees,
  });

  factory BookingModel.fromJson(Map<String, dynamic> json) {
    return BookingModel(
      id: json['id'] as String,
      bookingReference: json['bookingReference'] as String,
      festivalName: json['festivalName'] as String,
      city: json['city'] as String,
      country: json['country'] as String,
      startDate: json['startDate'] as String,
      participantCount: json['participantCount'] as int,
      totalAmount: (json['totalAmount'] as num).toDouble(),
      currency: json['currency'] as String,
      status: json['status'] as String,
      qrCodeData: json['qrCodeData'] as String?,
      attendees: (json['attendees'] as List<dynamic>)
          .map((e) => BookingAttendeeModel.fromJson(e as Map<String, dynamic>))
          .toList(),
    );
  }
}

class VisitorProfileModel {
  final String email;
  final String firstName;
  final String lastName;
  final String? phoneNumber;
  final String preferredCurrency;
  final String? nationality;
  final String? emergencyContact;

  const VisitorProfileModel({
    required this.email,
    required this.firstName,
    required this.lastName,
    this.phoneNumber,
    required this.preferredCurrency,
    this.nationality,
    this.emergencyContact,
  });

  factory VisitorProfileModel.fromJson(Map<String, dynamic> json) {
    return VisitorProfileModel(
      email: json['email'] as String,
      firstName: json['firstName'] as String,
      lastName: json['lastName'] as String,
      phoneNumber: json['phoneNumber'] as String?,
      preferredCurrency: json['preferredCurrency'] as String,
      nationality: json['nationality'] as String?,
      emergencyContact: json['emergencyContact'] as String?,
    );
  }
}
