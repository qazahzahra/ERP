using System.Data;
using WholesaleRetailERP.DAL;
using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public class VendorForm : PartyManagementFormBase
    {
        public VendorForm() : base("Vendors")
        {
        }

        protected override string IdColumnName => "VendorID";

        protected override DataTable GetData()
        {
            return new VendorDAL().List();
        }

        protected override bool ShowEntryDialog(int id)
        {
            VendorDAL dal = new VendorDAL();
            Vendor vendor = id > 0 ? dal.GetById(id) ?? new Vendor() : new Vendor();
            if (id > 0)
            {
                vendor.VendorID = id;
            }

            using PartyEditForm form = new PartyEditForm(id > 0 ? "Edit Vendor" : "Add Vendor");
            form.LoadVendor(vendor);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return false;
            }

            if (id > 0)
            {
                Vendor updated = form.VendorData;
                updated.VendorID = id;
                dal.Update(updated);
            }
            else
            {
                dal.Insert(form.VendorData);
            }

            return true;
        }

        protected override void DeleteRecord(int id)
        {
            new VendorDAL().Delete(id);
        }
    }
}
