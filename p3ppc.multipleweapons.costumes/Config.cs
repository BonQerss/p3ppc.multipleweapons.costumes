using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using p3ppc.multipleweapons.costumes.Template.Configuration;

namespace p3ppc.multipleweapons.costumes.Configuration
{
    public class Config : Configurable<Config>
    {
        public enum MakotoOutfit
        {
            [Display(Name = "No Costume Selected")]          Vanilla,
            [Display(Name = "Random")]                       Random,
            [Display(Name = "P3F Model Port Project")]       P3FModelPort,
            [Display(Name = "Joker from Persona 5")]         PhantomThief,
            [Display(Name = "Second Form Nahobino")]         Nahobino,
            [Display(Name = "Persona Q2")]                   Q2,
            [Display(Name = "Just-A-Phase")]                 JustAPhase,
            [Display(Name = "Messiah")]                      Messiah,
            [Display(Name = "Orpheus")]                      Orpheus,
            [Display(Name = "Orpheus Telos")]                OrpheusTelos,
            [Display(Name = "P4AU")]                         P4AU,
            [Display(Name = "P3R SEES Gear")]                P3R,
            [Display(Name = "Yasogami High")]                Yasogami,
            [Display(Name = "Velvet Room")]                  VelvetRoom,
            [Display(Name = "Butler Suit")]                  Butler,
            [Display(Name = "Summer School Uniform")]        Summer,
            [Display(Name = "The Answer - Shadow Protag")]   Answer,
            [Display(Name = "Agent Suit")]                   Agent,
            [Display(Name = "Featherman")]                   Featherman,
            [Display(Name = "Shujin Academy Uniform")]       Shujin,
        }

        public enum KotoneOutfit
        {
            [Display(Name = "No Costume Selected")]          Vanilla,
            [Display(Name = "Random")]                       Random,
            [Display(Name = "P3F Model Port Project")]       P3FModelPort,
            [Display(Name = "Violet from Persona 5 Royal")]  Violet,
            [Display(Name = "Joker from Persona 5")]         Joker,
            [Display(Name = "Shujin Academy Uniform")]       Shujin,
            [Display(Name = "Second Form Nahobino")]         Nahobino,
            [Display(Name = "Persona Q2")]                   Q2,
            [Display(Name = "Messiah")]                      Messiah,
            [Display(Name = "Orpheus")]                      Orpheus,
            [Display(Name = "Orpheus Telos")]                OrpheusTelos,
            [Display(Name = "Yasogami High")]                Yasogami,
            [Display(Name = "The Answer - Shadow Protag")]   Answer,
            [Display(Name = "Agent Suit")]                   Agent,
            [Display(Name = "Featherman")]                   Featherman,
            [Display(Name = "Velvet Room")]                  VelvetRoom,
            [Display(Name = "Christmas Outfit")]             Christmas,
        }

        [Category("Makoto Costumes")]
        [Display(Order = 0)]
        [DisplayName("SEES Uniform\n(bc001) replacement")]
        [DefaultValue(MakotoOutfit.P3FModelPort)]
        public MakotoOutfit Makoto_bc001 { get; set; } = MakotoOutfit.P3FModelPort;

        [Category("Makoto Costumes")]
        [Display(Order = 1)]
        [DisplayName("Swim Trunks\n(bc001_c0) replacement")]
        [DefaultValue(MakotoOutfit.P3FModelPort)]
        public MakotoOutfit Makoto_bc001_c0 { get; set; } = MakotoOutfit.P3FModelPort;

        [Category("Makoto Costumes")]
        [Display(Order = 2)]
        [DisplayName("Summer Casual\n(bc001_c1) replacement")]
        [DefaultValue(MakotoOutfit.P3FModelPort)]
        public MakotoOutfit Makoto_bc001_c1 { get; set; } = MakotoOutfit.P3FModelPort;

        [Category("Makoto Costumes")]
        [Display(Order = 3)]
        [DisplayName("Winter Casual\n(bc001_c2) replacement")]
        [DefaultValue(MakotoOutfit.P3FModelPort)]
        public MakotoOutfit Makoto_bc001_c2 { get; set; } = MakotoOutfit.P3FModelPort;

        [Category("Makoto Costumes")]
        [Display(Order = 4)]
        [DisplayName("Shirt of Chivalry\n(bc001_c5) replacement")]
        [DefaultValue(MakotoOutfit.P3FModelPort)]
        public MakotoOutfit Makoto_bc001_c5 { get; set; } = MakotoOutfit.P3FModelPort;

        [Category("Makoto Costumes")]
        [Display(Order = 5)]
        [DisplayName("Winter Uniform no SEES\n(bc001_c9) replacement")]
        [DefaultValue(MakotoOutfit.P3FModelPort)]
        public MakotoOutfit Makoto_bc001_c9 { get; set; } = MakotoOutfit.P3FModelPort;

        [Category("Makoto Costumes")]
        [Display(Order = 6)]
        [DisplayName("Final Battle\n(bc001_nx) replacement")]
        [DefaultValue(MakotoOutfit.P3FModelPort)]
        public MakotoOutfit Makoto_bc001_nx { get; set; } = MakotoOutfit.P3FModelPort;

        [Category("Kotone Costumes")]
        [Display(Order = 0)]
        [DisplayName("SEES Uniform\n(bc063) replacement")]
        [DefaultValue(KotoneOutfit.P3FModelPort)]
        public KotoneOutfit Kotone_bc063 { get; set; } = KotoneOutfit.P3FModelPort;

        [Category("Kotone Costumes")]
        [Display(Order = 1)]
        [DisplayName("Swimsuit\n(bc063_c0) replacement")]
        [DefaultValue(KotoneOutfit.P3FModelPort)]
        public KotoneOutfit Kotone_bc063_c0 { get; set; } = KotoneOutfit.P3FModelPort;

        [Category("Kotone Costumes")]
        [Display(Order = 2)]
        [DisplayName("Summer Casual\n(bc063_c1) replacement")]
        [DefaultValue(KotoneOutfit.P3FModelPort)]
        public KotoneOutfit Kotone_bc063_c1 { get; set; } = KotoneOutfit.P3FModelPort;

        [Category("Kotone Costumes")]
        [Display(Order = 3)]
        [DisplayName("Winter Casual\n(bc063_c2) replacement")]
        [DefaultValue(KotoneOutfit.P3FModelPort)]
        public KotoneOutfit Kotone_bc063_c2 { get; set; } = KotoneOutfit.P3FModelPort;

        [Category("Kotone Costumes")]
        [Display(Order = 4)]
        [DisplayName("Maid Outfit\n(bc063_c3) replacement")]
        [DefaultValue(KotoneOutfit.P3FModelPort)]
        public KotoneOutfit Kotone_bc063_c3 { get; set; } = KotoneOutfit.P3FModelPort;

        [Category("Kotone Costumes")]
        [Display(Order = 5)]
        [DisplayName("High-Cut Armor\n(bc063_c5) replacement")]
        [DefaultValue(KotoneOutfit.P3FModelPort)]
        public KotoneOutfit Kotone_bc063_c5 { get; set; } = KotoneOutfit.P3FModelPort;

        [Category("Kotone Costumes")]
        [Display(Order = 6)]
        [DisplayName("Winter Uniform no SEES\n(bc063_c9) replacement")]
        [DefaultValue(KotoneOutfit.P3FModelPort)]
        public KotoneOutfit Kotone_bc063_c9 { get; set; } = KotoneOutfit.P3FModelPort;

        [Category("Kotone Costumes")]
        [Display(Order = 7)]
        [DisplayName("Final Battle\n(bc063_nx) replacement")]
        [DefaultValue(KotoneOutfit.P3FModelPort)]
        public KotoneOutfit Kotone_bc063_nx { get; set; } = KotoneOutfit.P3FModelPort;
    }

    public class ConfiguratorMixin : ConfiguratorMixinBase
    {
    }
}
