using System.Collections.Generic;

namespace Game.Builds.Editor
{
    /// <summary>Stops a build that has a card or effect saved half finished.</summary>
    public class CardProblemCheck : BuildCheck
    {
        public override string Id => "card-problems";

        public override string Title => "Every card is finished";

        public override string Fix => "Open Game > Card editor, which lists what is wrong with each card.";

        public override IEnumerable<string> FindProblems(BuildContext context) => context.CardProblems;
    }
}
