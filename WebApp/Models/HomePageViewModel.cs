
using WebApp.Controllers;

namespace WebApp.Models
{
    public class HomePageViewModel
    {
        public SiteProfile SiteProfile{ get; set; }
        public List<Post> Posts { get; set; }
     

        public HomePageViewModel(SiteProfile siteProfile, List<Post> posts)
        {
            SiteProfile = siteProfile;
            Posts = posts;
        }
    }
}
