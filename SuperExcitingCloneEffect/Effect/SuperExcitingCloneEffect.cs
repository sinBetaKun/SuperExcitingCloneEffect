using SuperExcitingCloneEffect.Classes;
using SuperExcitingCloneEffect.Controllers.CloneValueList;
using SuperExcitingCloneEffect.Interfaces;
using SuperExcitingCloneEffect.Properties;
using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Exo;
using YukkuriMovieMaker.Player.Video;
using YukkuriMovieMaker.Plugin;
using YukkuriMovieMaker.Plugin.Effects;
using YukkuriMovieMaker.Project;

namespace SuperExcitingCloneEffect.Effect
{
    [PluginDetails(AuthorName = "sinβ", ContentId = "sm47057628")]
    [VideoEffect(nameof(TextResource.Plugin_Name), [nameof(TextResource.Plugin_Category)],
        [nameof(TextResource.Plugin_Tag_1)],
        isAviUtlSupported: false, ResourceType = typeof(TextResource))]
    public class SuperExcitingCloneEffect : VideoEffectBase
    {
        public override string Label => TextResource.Plugin_Name + $" ({ManagedItems.OfType<CloneValue>().Count()})";

        [Display]
        [CloneValueList(PropertyEditorSize = PropertyEditorSize.FullWidth)]
        public ImmutableList<IManagedItem> ManagedItems
        {
            get;
            set => Set(ref field, value, nameof(ManagedItems), nameof(Label));
        } = [new CloneValue()];

        public override IEnumerable<string> CreateExoVideoFilters(int keyFrameIndex, ExoOutputDescription exoOutputDescription)
        {
            return [];
        }

        public override IVideoEffectProcessor CreateVideoEffect(IGraphicsDevicesAndContext devices)
        {
            return new SuperExcitingCloneEffectProcessor(devices, this);
        }

        public override IEnumerable<string> GetFiles() => [.. ManagedItems.Select(x => x.GetFiles()).SelectMany(x => x)];

        public override void ReplaceFile(string from, string to)
        {
            foreach (IFileItem item in ManagedItems)
                item.ReplaceFile(from, to);
        }

        public override IEnumerable<TimelineResource> GetResources()
        {
            foreach (TimelineResource tr in base.GetResources())
                yield return tr;

            foreach (var item in ManagedItems)
                foreach (TimelineResource tr_1 in item.GetResources())
                    yield return tr_1;
        }

        protected override IEnumerable<IAnimatable> GetAnimatables() => [.. ManagedItems];
    }
}
