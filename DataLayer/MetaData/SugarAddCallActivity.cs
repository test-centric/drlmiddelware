using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class RequestSugarAddCallActivity
    {

        [DataMember(Name = "name", Order = 0)]
        public string CustomerName { get; set; }

        [DataMember(Name = "account_id", Order = 1)]
        public string CustomerID { get; set; }

        [DataMember(Name = "activity_date", Order = 2)]
        public string ActivityDate { get; set; }

        [DataMember(Name = "activity_type", Order = 3)]
        public string ActivityType { get; set; }

        [DataMember(Name = "account_from_your_list", Order = 4)]
        public bool AccountFromYourList { get; set; }

        [DataMember(Name = "gratis_product_used", Order = 5)]
        public List<string> GratisProductUsed { get; set; }


        [DataMember(Name = "amount_purchased", Order = 7)]
        public string AmountPurchased { get; set; }

        [DataMember(Name = "objective", Order = 8)]
        public string Objective { get; set; }

        [DataMember(Name = "results", Order = 9)]
        public string Results { get; set; }

        [DataMember(Name = "notes_comments", Order = 10)]
        public string NotesComments { get; set; }
    }


    [DataContract]
    public class ResponseSugarAddCallActivity
    {
        [DataMember(Name = "my_favorite", Order = 0)]
        public bool MyFavorite { get; set; }

        [DataMember(Name = "following", Order = 1)]
        public bool Following { get; set; }

        [DataMember(Name = "id", Order = 2)]
        public string ActivityID { get; set; }

        [DataMember(Name = "name", Order = 3)]
        public string CustomerName { get; set; }

        [DataMember(Name = "date_entered", Order = 4)]
        public string DateEntered { get; set; }

        [DataMember(Name = "date_modified", Order = 5)]
        public string DateModified { get; set; }

        [DataMember(Name = "modified_user_id", Order = 6)]
        public string ModifiedUserID { get; set; }

        [DataMember(Name = "modified_by_name", Order = 7)]
        public string ModifiedByName { get; set; }

        [DataMember(Name = "created_by", Order = 8)]
        public string CreatedBy { get; set; }

        [DataMember(Name = "doc_owner", Order = 9)]
        public string DocOwner { get; set; }

        [DataMember(Name = "user_favorites", Order = 10)]
        public string UserFavorites { get; set; }

        [DataMember(Name = "description", Order = 11)]
        public string Description { get; set; }

        [DataMember(Name = "deleted", Order = 12)]
        public bool Deleted { get; set; }

        [DataMember(Name = "account_id", Order = 13)]
        public string CustomerID { get; set; }

        [DataMember(Name = "account_name", Order = 14)]
        public string AccountName { get; set; }

        [DataMember(Name = "account_no", Order = 15)]
        public string CustomerAccountNo { get; set; }

        [DataMember(Name = "activity_date", Order = 16)]
        public string ActivityDate { get; set; }

        [DataMember(Name = "activity_type", Order = 17)]
        public string ActivityType { get; set; }

        [DataMember(Name = "account_from_your_list", Order = 18)]
        public bool AccountFromYourList { get; set; }

        [DataMember(Name = "gratis_product_used", Order = 19)]
        public List<string> GratisProductUsed { get; set; }

        [DataMember(Name = "currency_id", Order = 21)]
        public string CurrencyID { get; set; }

        [DataMember(Name = "amount_purchased", Order = 22)]
        public string AmountPurchased { get; set; }

        [DataMember(Name = "objective", Order = 23)]
        public string Objective { get; set; }

        [DataMember(Name = "results", Order = 24)]
        public string Results { get; set; }

        [DataMember(Name = "notes_comments", Order = 25)]
        public string NotesComments { get; set; }

        [DataMember(Name = "_acl", EmitDefaultValue = false, Order = 26)]
        public object _Acl { get; set; }

        [DataMember(Name = "_module", EmitDefaultValue = false, Order = 27)]
        public string _Module { get; set; }

    }

}


