//Code for Sign (Container)
using GumRuntime;
using MonoGameGum.GueDeriving;
using Gum.Converters;
using Gum.DataTypes;
using Gum.Managers;
using Gum.Wireframe;

using RenderingLibrary.Graphics;

using System.Linq;

partial class SignRuntime : ContainerRuntime
{
    [System.Runtime.CompilerServices.ModuleInitializer]
    public static void RegisterRuntimeType()
    {
        GumRuntime.ElementSaveExtensions.RegisterGueInstantiationType("Sign", typeof(SignRuntime));
    }
    public TextRuntime SignText { get; protected set; }

    public string Text
    {
        get => SignText.Text;
        set => SignText.Text = value;
    }

    public SignRuntime(bool fullInstantiation = true, bool tryCreateFormsObject = true)
    {
        if(fullInstantiation)
        {
        }

        this.Height = 0f;
        this.HeightUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToChildren;
        this.Width = 0f;
        this.WidthUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToChildren;

        InitializeInstances();

        ApplyDefaultVariables();
        AssignParents();
        if(tryCreateFormsObject)
        {
        }
        CustomInitialize();
    }
    protected virtual void InitializeInstances()
    {
        SignText = new TextRuntime();
        SignText.Name = "SignText";
    }
    protected virtual void AssignParents()
    {
        this.Children.Add(SignText);
    }
    private void ApplyDefaultVariables()
    {
        this.SignText.CustomFontFile = @"..\fonts\ui_0.fnt";
        this.SignText.FontScale = 10f;
        this.SignText.HeightUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToChildren;
        this.SignText.Text = @"000:1234";
        this.SignText.UseCustomFont = true;
        this.SignText.WidthUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToChildren;

    }
    partial void CustomInitialize();
}
