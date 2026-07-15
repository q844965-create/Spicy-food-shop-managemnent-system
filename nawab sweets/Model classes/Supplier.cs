using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Model_classes
{
    internal class Supplier
    {

        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string SupplierPhone { get; set; }
        public string SupplierAddress { get; set; }
        public string SupplierStatus { get; set; }
        public string SuppliedProducts { get; set; }
        public string SupplierDescription { get; set; }

        public Supplier() { }

        public Supplier(int SupplierId, string SupplierName, string SupplierPhone, string SupplierAddress, string SupplierStatus, string SuppliedProducts = null, string SupplierDescription = null)
        {
            this.SupplierId = SupplierId;
            this.SupplierName = SupplierName;
            this.SupplierPhone = SupplierPhone;
            this.SupplierAddress = SupplierAddress;
            this.SupplierStatus = SupplierStatus;
            this.SuppliedProducts = SuppliedProducts;
            this.SupplierDescription = SupplierDescription;
        }
    }
}