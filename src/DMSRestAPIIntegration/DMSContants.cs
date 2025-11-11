using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMSRestAPIIntegration
{
    public static class DMSContants
    {
        public static class CommonParameters
        {
            public const string string_zero_value = "0";
            public const string string_true_value = "true";
            public const string string_false_value = "false";
            public const string string_disable_value = "Disable";
            public const int int_zero_value = 0;
            public const long long_zero_value = 0;
        }
        public static class NodeType
        {
            public const string room_node_type = "room";
            public const string cabinet_node_type = "cabinet";
            public const string draw_node_type = "drawer";
            public const string folder_node_type = "folder";
        }
    }
}
