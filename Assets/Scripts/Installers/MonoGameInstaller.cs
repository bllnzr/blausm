using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MonoGameInstaller : MonoInstaller<MonoGameInstaller>
{

    private string _SceneRoot = null;

    private string SCENE_ROOT
    {
        get
        {
            if (_SceneRoot != null)
                return _SceneRoot;

            _SceneRoot = WindowController.Instance.SceneRoot.GetFullPath();

            return _SceneRoot;
        }
    }

    public override void InstallBindings()
    {
        Container.BindInstance<MonoBehaviour>(this);

        InitModel();
        InitViews();
        InitScreens();
    }

    private void InitModel()
    {
        Container
            .Bind<IDataProvider>()
            //.To<MockDataProvider>()
            .To<OnlineDataProvider>()
            .AsSingle();

      
    }

    private void InitScreens()
    {
        // ***
        // CONTROLLERS
        // ***



        Container
            .Bind<introScreenController>()
            .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/Intro/Intro_Controller")
            .UnderTransformGroup(SCENE_ROOT)
            .AsSingle()
            .NonLazy();

        Container
          .Bind<LoginScreenViewController>()
          .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/Login/login_controller")
          .UnderTransformGroup(SCENE_ROOT)
          .AsSingle()
          .NonLazy();

        Container
        .Bind<profilesetupcontroller>()
        .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/profilesetup/profilesetup_Controller")
        .UnderTransformGroup(SCENE_ROOT)
        .AsSingle()
        .NonLazy();

        Container
      .Bind<profileQuestions_nuroparent_controller>()
      .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/profileQuestions/profilequetions_nuroparent_Controller")
      .UnderTransformGroup(SCENE_ROOT)
      .AsSingle()
      .NonLazy();

        Container
     .Bind<profilequetions_nuro_diverse_parent_controller>()
     .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/profileQuestions 1/profilequetions_nuro_diverse_parent_Controller")
     .UnderTransformGroup(SCENE_ROOT)
     .AsSingle()
     .NonLazy();

        Container
     .Bind<profilequetions_neruodiverse_adult_controller>()
     .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/profileQuestions 2/profilequetions_neruodiverse_adult_controller")
     .UnderTransformGroup(SCENE_ROOT)
     .AsSingle()
     .NonLazy();

        Container
   .Bind<findyourcircle_controller>()
   .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/find your circle/findyourcircle_controller")
   .UnderTransformGroup(SCENE_ROOT)
   .AsSingle()
   .NonLazy();

        Container
  .Bind<add_resource_controller>()
  .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/AddResources/add_resource_controller")
  .UnderTransformGroup(SCENE_ROOT)
  .AsSingle()
  .NonLazy();


        // ***
        // VIEWS
        // ***


        Container
            .BindFactory<LoadingScreenView, LoadingScreenView.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/Intro/intro");

        Container
           .BindFactory<LoginScreenView, LoginScreenView.Factory>()
           .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/Login/login_view");

        Container
        .BindFactory<profilesetupview, profilesetupview.Factory>()
        .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/profilesetup/profilesetup");

        Container
       .BindFactory<profilequetions_nuroparent_view, profilequetions_nuroparent_view.Factory>()
       .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/profileQuestions/profilequetions_nuroparent");

        Container
     .BindFactory<profilequetions_nuro_diverse_parent_view, profilequetions_nuro_diverse_parent_view.Factory>()
     .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/profileQuestions 1/profilequetions_nuro_diverse_parent");

        Container
     .BindFactory< profilequetions_neruodiverse_adult_view , profilequetions_neruodiverse_adult_view.Factory>()
     .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/profileQuestions 2/profilequetions_neruodiverse_adult");

        Container
 .BindFactory<findyourcircle_view, findyourcircle_view.Factory>()
 .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/find your circle/findyourcircle");

        Container
  .BindFactory< add_resource_view , add_resource_view.Factory>()
  .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/AddResources/add_resource");

    }

    private void InitViews()
    {
        Container
            .BindFactory<Action<string>, SearchBar, SearchBar.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/Views/search_bar");

        Container
            .BindFactory<NavBar, NavBar.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/Views/nav_bar");

        Container
            .BindFactory<CreationProgressBar, CreationProgressBar.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/Views/creation_progress_bar");

     

        Container
            .BindFactory<TabView.TabDef, TabButton, TabButton.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/Views/TabedView/tab_button");

        Container
            .BindFactory<int, List<TabView.TabDef>, TabView, TabView.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/Views/TabedView/tab_view");

     

        Container
            .BindFactory<Func<RawImageButton>, HorizontalScrollView, HorizontalScrollView.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/Views/ScrollView2D/horizontal_scroll_view");

        Container
            .BindFactory<Func<RawImageButton>, HorizontalScrollView, HorizontalScrollView.Factory>()
            .WithId("gift")
            .FromComponentInNewPrefabResource("Prefabs/Views/ScrollView2D/gift_card_horizontal_scroll_view");

        Container
            .BindFactory<Func<RawImageButton>, HorizontalScrollView, HorizontalScrollView.Factory>()
            .WithId("photo")
            .FromComponentInNewPrefabResource("Prefabs/Views/ScrollView2D/photo_card_horizontal_scroll_view");

        Container
            .BindFactory<Func<HorizontalScrollView>, ScrollView2D, ScrollView2D.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/Views/ScrollView2D/scroll_view_2d");

        Container
            .Bind<Button>()
            .WithId("dummy_card_button")
            .FromComponentInNewPrefabResource("Prefabs/Views/ScrollView2D/dummy_card_button")
            .AsTransient();

        Container
            .Bind<RawImageButton>()
            .WithId("photo_card_button")
            .FromComponentInNewPrefabResource("Prefabs/Views/ScrollView2D/photo_card_button")
            .AsTransient();

        Container
            .Bind<RawImageButton>()
            .WithId("gift_card_button")
            .FromComponentInNewPrefabResource("Prefabs/Views/ScrollView2D/gift_card_button")
            .AsTransient();

        Container
            .BindFactory<string, SectionHeader, SectionHeader.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/Views/section_header");

      

        Container
            .BindFactory<string, float, Action<int>, List<VerticallOption.VerticalOptionData>, VerticallOptionPicker, VerticallOptionPicker.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/Views/VerticallOptionPicker/verticall_option_picker");

        Container
            .BindFactory<VerticallOption.VerticalOptionData, VerticallOption, VerticallOption.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/Views/VerticallOptionPicker/verticall_option");

        Container
            .BindFactory<Sprite, string, SideMenuButton, SideMenuButton.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/ScreenControllers/SideMenu/View/side_menu_button");

        Container
            .BindFactory<String, Action, ErrorAlert, ErrorAlert.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/Views/error_view");



        Container
            .BindFactory<String[], Action<bool>, AcceptDeclinePicker, AcceptDeclinePicker.Factory>()
            .FromComponentInNewPrefabResource("Prefabs/Views/accept_decline_picker");


    }
}
