using CommunityToolkit.Maui.Views; // 引用 Toolkit
using System.Collections.ObjectModel;

namespace PT
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Artwork> LeftArtworks { get; set; }
        public ObservableCollection<Artwork> RightArtworks { get; set; }

        public MainPage()
        {
            InitializeComponent();

            // 1. 左边那一列的数据
            LeftArtworks = new ObservableCollection<Artwork>
            {
                new Artwork {
                    Title = "Peach Tree in Blossom",
                    Price = "$950,000",
                    ImageUrl = "drawfive.jpg",
                    Height = 260
                },
                new Artwork {
                    Title = "Wheat Field with Crypresses",
                    Price = "$2,200,000",
                    ImageUrl = "drawthree.jpg",
                    Height = 160
                },
                new Artwork {
                    Title = "Starry Night Over the Rhone",
                    Price = "$5,500,000",
                    ImageUrl = "drawone.jpg",
                    Height = 180
                }
            };

            // 2. 右边那一列的数据
            RightArtworks = new ObservableCollection<Artwork>
            {
                new Artwork {
                    Title = "The Yellow House",
                    Price = "$1,950,000",
                    ImageUrl = "drawseven.jpg",
                    Height = 160
                },
                new Artwork {
                    Title = "SunFlowers",
                    Price = "$1,200,000",
                    ImageUrl = "drawsix.jpg",
                    Height = 240
                },
                new Artwork {
                    Title = "Starry Night",
                    Price = "$15,200,000",
                    ImageUrl = "drawtwo.jpg",
                    Height = 160
                }
            };

            BindingContext = this;
        }

        // 👇👇👇 ⚠️ 必须要有这个函数，否则会报错 "Method not found"
        private void OnReadLessTapped(object sender, TappedEventArgs e)
        {
            // 强制关闭名为 BioExpander 的折叠栏
            BioExpander.IsExpanded = false;
        }
    }

    // 数据模型
    public class Artwork
    {
        public string Title { get; set; }
        public string Price { get; set; }
        public string ImageUrl { get; set; }
        public double Height { get; set; }
    }
}