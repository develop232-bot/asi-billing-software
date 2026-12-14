using System;
using System.Collections.Generic;
using Google.Cloud.Firestore;

namespace AsiErp.Models
{
    [FirestoreData]
    public class PurchaseDoc
    {
        [FirestoreProperty("id")]
        public string Id { get; set; } = string.Empty;

        [FirestoreProperty("kind")]
        public string Kind { get; set; } = "raw"; // raw, ready, gen

        [FirestoreProperty("no")]
        public string BillNo { get; set; } = string.Empty;

        [FirestoreProperty("ref")]
        public string VendorBillRef { get; set; } = string.Empty;

        [FirestoreProperty("date")]
        public string Date { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

        [FirestoreProperty("party")]
        public string Party { get; set; } = string.Empty;

        [FirestoreProperty("contactPerson")]
        public string ContactPerson { get; set; } = string.Empty;

        [FirestoreProperty("phone")]
        public string Phone { get; set; } = string.Empty;

        [FirestoreProperty("saleType")]
        public string SaleType { get; set; } = "Cash"; // Cash, Credit

        [FirestoreProperty("creditDays")]
        public int CreditDays { get; set; }

        [FirestoreProperty("paymentDue")]
        public string PaymentDueDate { get; set; } = string.Empty;

        [FirestoreProperty("net")]
        public double NetAmount { get; set; }

        [FirestoreProperty("tax")]
        public double TaxAmount { get; set; }

        [FirestoreProperty("gross")]
        public double GrossAmount { get; set; }

        [FirestoreProperty("paid")]
        public double PaidAmount { get; set; }

        [FirestoreProperty("lines")]
        public List<PurchaseLine> Lines { get; set; } = new();

        public double BalanceAmount => Math.Max(0, Math.Round(GrossAmount - PaidAmount, 2));

        public string Status
        {
            get
            {
                if (PaidAmount >= GrossAmount - 0.5) return "Paid";
                if (PaidAmount <= 0.05) return "Unpaid";
                return "Partial";
            }
        }

        public bool CanPay => Status != "Paid" && BalanceAmount > 0.5;
        public System.Windows.Visibility PayVisibility => CanPay ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;

        public string InvoiceNo => !string.IsNullOrWhiteSpace(VendorBillRef) ? VendorBillRef : BillNo;

        public string KindLabel => Kind switch
        {
            "raw" => "Raw Material Stock",
            "ready" => "Readymade Stock",
            "gen" => "General Supplies",
            _ => Kind
        };

        public string KindColor => Kind switch
        {
            "raw" => "#B45309",
            "ready" => "#15803D",
            "gen" => "#7E22CE",
            _ => "#475569"
        };

        public string KindBackground => Kind switch
        {
            "raw" => "#FEF3C7",
            "ready" => "#DCFCE7",
            "gen" => "#F3E8FF",
            _ => "#F1F5F9"
        };

        public string KindBorderBrush => Kind switch
        {
            "raw" => "#FDE68A",
            "ready" => "#BBF7D0",
            "gen" => "#E9D5FF",
            _ => "#E2E8F0"
        };
    }
}
