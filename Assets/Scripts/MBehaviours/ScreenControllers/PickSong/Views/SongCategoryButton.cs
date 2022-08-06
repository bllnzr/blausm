using System;
using TinyMessenger;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(SongCategoryButtonObjects))]
public class SongCategoryButton : Button
{

    [Inject]
    protected SongCategoryModel _CategoryModel;

    [Inject]
    protected Action _Action;

    public string Name => _CategoryModel.name;

    private SongCategoryButtonObjects _SongCatObj;

    [Inject]
    protected void Inject()
    {
        _SongCatObj = GetComponent<SongCategoryButtonObjects>();

        _SongCatObj.CategoryName.text = _CategoryModel.name;

        onClick
            .AddListener(() =>
            {
                TinyMessengerHub
                    .Instance
                    .Publish(Msg.PlaySound.Get(SoundController.Sounds.BUTTON_CLICK));

                _Action();
            });
    }

    private void Update()
    {
        _SongCatObj.CategoryName.color = IsPressed() ?
            _SongCatObj.PressedLabel :
            _SongCatObj.NormalLabel;
    }

    public class Factory : Factory<Action, SongCategoryModel, SongCategoryButton> { }
}
