using System;
using System.Collections.Generic;
using UnityEngine;

namespace Boss3AI
{
    /// <summary>
    /// Base class for nodes in the third boss behavior tree.
    /// </summary>
    public abstract class Boss3Node
    {
        /// <summary>
        /// Executes the node.
        /// </summary>
        /// <param name="boss">The boss controller instance.</param>
        /// <returns>True if the execution was successful and false otherwise.</returns>
        public abstract bool Execute(Boss3Controller boss);

        /// <summary>
        /// Represents an action node in the behavior tree.
        /// </summary>
        public class ActionNode : Boss3Node
        {
            private Func<Boss3Controller, bool> _action;

            // stores action
            public ActionNode(Func<Boss3Controller, bool> action) { _action = action; }

            // executes the associated action and returns true if execution goes through
            public override bool Execute(Boss3Controller boss) { return _action(boss); }
        }

        /// <summary>
        /// Represents a condition node in the behavior tree.
        /// </summary>
        public class ConditionNode : Boss3Node
        {
            private Func<Boss3Controller, bool> _condition;

            // stores condition
            public ConditionNode(Func<Boss3Controller, bool> condition) { _condition = condition; }

            // evaluates condition
            public override bool Execute(Boss3Controller boss) { return _condition(boss); }
        }

        /// <summary>
        /// Represents a selector node that executes child nodes until one succeeds.
        /// </summary>
        public class SelectorNode : Boss3Node
        {
            private List<Boss3Node> _children;

            // stores children
            public SelectorNode(List<Boss3Node> children) { _children = children; }

            public override bool Execute(Boss3Controller boss)
            {
                // finds first child node that succeeds
                foreach (var child in _children) if (child.Execute(boss)) return true;
                return false;
            }
        }

        /// <summary>
        /// Represents a sequence node that executes child nodes in order.
        /// </summary>
        public class SequenceNode : Boss3Node
        {
            private List<Boss3Node> _children;

            // stores children
            public SequenceNode(List<Boss3Node> children) { _children = children; }

            public override bool Execute(Boss3Controller boss)
            {
                // returns false once a child fails
                foreach (var child in _children) if (!child.Execute(boss)) return false;
                return true;
            }
        }
    }
}