using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ObrozovAAG.Models;
using ReactiveUI.Fody.Helpers;
using ReactiveUI;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using System;
using ObrozovAAG.Data;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Media;
using System.Xml.Linq;
using System.Collections.Generic;
using DynamicData;

namespace ObrozovAAG.ViewModels;

public class MainViewModel : ViewModelBase
{
    [Reactive] public SolidColorBrush BorderChange { get; set; } = new SolidColorBrush(Color.Parse("#bf9f62"));
    public string NameBox {  get; set; }
    public string DescriptionBox { get; set; }
    public string CreatorBox {  get; set; }
    public string TextBox {  get; set; }

    public string AccNameBox { get; set; }
    public string PasswordBox { get; set; }
    public string EmailBox { get; set; }
    public string CommentsBox { get; set; }

    [Reactive]
    public ICommand Back { get; set; }
    [Reactive]
    public ICommand CreateCourse { get; set; }
    [Reactive]
    public GridLength Col1 { get; set; } = new GridLength(0);
    [Reactive]
    public GridLength Col2 { get; set; } = new GridLength(1, GridUnitType.Star);
    [Reactive]
    public Bitmap? TextImg { get; set; }
    [Reactive]
    public Bitmap? CommentImg { get; set; }
    [Reactive]
    public Bitmap? AvatarImg { get; set; }
    [Reactive]
    public ObservableCollection<CourseAccaunt> ListItems { get; set; }
    [Reactive]
    public ICommand CreateAcc { get; set; }
    public ICommand CreateComm { get; set; }
    [Reactive] public CourseAccaunt SelItem { get; set; }

    public MainViewModel()
    {

        CreateComm = ReactiveCommand.Create(() =>
        {
            DataBase db = new DataBase();
            if (CommentsBox != null )
            {
                var user = new CourseAccaunt { Comments=CommentsBox };
                db.CourseAccaunt.Add(user);
                db.SaveChanges();
                ListItems = new ObservableCollection<CourseAccaunt>(db.CourseAccaunt.ToList());
                BorderChange = new SolidColorBrush(Colors.Black);
            }
            else
            {
                BorderChange = new SolidColorBrush(Colors.Red);
            }

        });

        CreateAcc = ReactiveCommand.Create(() =>
        {
            DataBase db = new DataBase();
            if (AccNameBox != null && PasswordBox != null && EmailBox != null)
            {
                var user = new CourseAccaunt { AccauntName = AccNameBox, AccauntPassword = PasswordBox, AccauntEMail = EmailBox};
                db.CourseAccaunt.Add(user);
                db.SaveChanges();
                ListItems = new ObservableCollection<CourseAccaunt>(db.CourseAccaunt.ToList());
                BorderChange = new SolidColorBrush(Colors.Black);
            }
            else
            {
                BorderChange = new SolidColorBrush(Colors.Red);
            }

        });

        CreateCourse = ReactiveCommand.Create(() =>
        {
            DataBase db = new DataBase();
            if (NameBox != null && DescriptionBox !=null && TextBox != null && CreatorBox !=null)
            {
                var user = new CourseAccaunt { DateYOU=DateTime.Now , Name = NameBox, Description = DescriptionBox ,Text = TextBox , Creator=CreatorBox };
                db.CourseAccaunt.Add(user);
                db.SaveChanges();
                ListItems = new ObservableCollection<CourseAccaunt>(db.CourseAccaunt.ToList());
                BorderChange = new SolidColorBrush(Colors.Black);
            }
            else
            {
               BorderChange= new SolidColorBrush(Colors.Red);
            }
        });

        Back = ReactiveCommand.Create(() =>
        {
           Col1 = new GridLength(0);
           Col2 = new GridLength(1, GridUnitType.Star);
           SelItem = null;
        });

        using (DataBase db = new DataBase())
        {
                ListItems = new ObservableCollection<CourseAccaunt>(db.CourseAccaunt.ToList());
        }
        var bitmap = new Bitmap(AssetLoader.Open(new Uri("avares://ObrozovAAG/Assets/Text.png")));
        TextImg = bitmap;
        var bitmap1 = new Bitmap(AssetLoader.Open(new Uri("avares://ObrozovAAG/Assets/Comment.png")));
        CommentImg = bitmap1;
        var bitmap2 = new Bitmap(AssetLoader.Open(new Uri("avares://ObrozovAAG/Assets/Avatar.png")));
        AvatarImg = bitmap2;

        this.WhenAnyValue(x => x.SelItem).Subscribe(x =>
        {
            if(SelItem != null)
            {
                Col2 = new GridLength(0);
                Col1 = new GridLength(1, GridUnitType.Star);
            }
        });
    }
}
