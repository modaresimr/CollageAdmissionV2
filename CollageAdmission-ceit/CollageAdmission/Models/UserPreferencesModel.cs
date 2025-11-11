using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Web;
using CollageAdmission.DataModel;

namespace CollageAdmission.Models
{
    public class UserPreferencesModel
    {
        public List<UserPreferenceModel> UserPreferences { get; set; }
        //[StringLength(100, ErrorMessage = "{0} باید در قالب مناسب باشد.", MinimumLength = 5)]
        [DisplayName("وب سایت")]
        public string WebSite { get; set; }

        public int ValidationCode { get; set; }

        public Bitmap QrCode{ get; set; }
        
        public UserPreferencesModel()
        {
            
        }
        public UserPreferencesModel(IEnumerable<UserPrefrence> collection)
        {
            UserPreferences = collection.Select(p => new UserPreferenceModel()
                {
                    UserId = p.UserId,
                    Order = p.Order,
                    PrefrenceId = p.PreferenceUserId,
                    PrefrenceName = p.PreferenceUser.Name + " " + p.PreferenceUser.Family,
                    PrefrenceWebPage = p.PreferenceUser.WebPage,
                    Valence = p.PreferenceUser.Valence,
                    PrefrenceUserId = p.PreferenceUserId
                }).OrderBy(p=>p.Order).ToList();
        
        }


        public DataModel.User User { get; set; }
    }

    public class UserPreferenceModel
    {

        public int UserId { get; set; }

        public int Order { get; set; }

        public int Valence { get; set; }

        public int PrefrenceId { get; set; }
        public int PrefrenceUserId { get; set; }

        public string PrefrenceName { get; set; }

        public string PrefrenceWebPage { get; set; }
    }
}