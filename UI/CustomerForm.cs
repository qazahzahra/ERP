using System.Data;
using WholesaleRetailERP.DAL;
using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public class CustomerForm : PartyManagementFormBase
    {
        public CustomerForm() : base("Customers")
        {
        }

        protected override string IdColumnName => "CustomerID";

        protected override DataTable GetData()
        {
            return new CustomerDAL().List();
        }

        protected override bool ShowEntryDialog(int id)
        {
            CustomerDAL dal = new CustomerDAL();
            Customer customer = id > 0 ? dal.GetById(id) ?? new Customer() : new Customer();
            if (id > 0)
            {
                customer.CustomerID = id;
            }

            using PartyEditForm form = new PartyEditForm(id > 0 ? "Edit Customer" : "Add Customer");
            form.LoadCustomer(customer);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return false;
            }

            if (id > 0)
            {
                Customer updated = form.CustomerData;
                updated.CustomerID = id;
                dal.Update(updated);
            }
            else
            {
                dal.Insert(form.CustomerData);
            }

            return true;
        }

        protected override void DeleteRecord(int id)
        {
            new CustomerDAL().Delete(id);
        }
    }
}
