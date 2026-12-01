using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParcelTrack.Models
{
    // One parcel, one way to a branch.
    public class Parcel
    {
        public int Id { get; set; }

        // The code printed on the label, e.g. PT-100101. No two parcels share one (a unique index).
        [StringLength(9, ErrorMessage = "The tracking code is at most 9 characters")]
        public string TrackingCode { get; set; } = "";

        [Display(Name = "Recipient")]
        [Required(ErrorMessage = "Give the name of the person it is for")]
        [StringLength(50, ErrorMessage = "The name is at most 50 characters")]
        public string Recipient { get; set; } = "";

        [Display(Name = "Weight (kg)")]
        [Range(0.1, 30, ErrorMessage = "Weight must be from 0.1 kg to 30 kg")]
        public double WeightKg { get; set; }

        [Display(Name = "Distance (km)")]
        [Range(0.1, 500, ErrorMessage = "Distance must be from 0.1 km to 500 km")]
        public double Distance { get; set; }

        public decimal DeliveryFee { get; set; }

        // Received, In Transit, Ready for pickup or Delivered
        [Display(Name = "Status")]
        [Required(ErrorMessage = "Pick a status")]
        public string Status { get; set; } = "Received";

        // Foreign key: the branch the parcel goes to
        [Display(Name = "Branch")]
        [Required(ErrorMessage = "Pick a branch")]
        public int BranchId { get; set; }

        // Navigation property: the Branch itself, null until Include fills it
        public Branch? Branch { get; set; }
    }
}
