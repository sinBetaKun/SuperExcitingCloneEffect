using System.Collections.Immutable;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Plugin.Effects;
using YukkuriMovieMaker.Project;

namespace SuperExcitingCloneEffect.Interfaces
{
    public interface IManagedItem : IAnimatable, IFileItem
    {
        public int Depth { get; set; }

        public int ParentIndex { get; set; }

        public bool Hide { get; set; }

        public string NameTag { get; set; }

        public int Offset { get; set; }

        public string Comment { get; set; }

        public ImmutableList<IVideoEffect> Effects { get; set; }
    }
}
