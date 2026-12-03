namespace AOC_2022
{
    public class Day13 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;
            List<PacketPair> packets = [];

            int total = 0;

            for (int i = 0; i < input.Length; i+=3)
            {
                packets.Add(new PacketPair(input[i], input[i + 1]));
            }

            for(int i = 0; i < packets.Count; i++)
            {
                var packetPair = packets[i];
                if (packetPair.Compare())
                {
                    total += (i + 1);
                }
            }

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;
            List<Packet> packets = [];
            PacketPair dividers = new("[[2]]", "[[6]]", true);
            packets.Add(dividers.Packet1);
            packets.Add(dividers.Packet2);

            int total = 1;

            for (int i = 0; i < input.Length; i += 3)
            {
                PacketPair pair = new PacketPair(input[i], input[i + 1]);
                packets.Add(pair.Packet1);
                packets.Add(pair.Packet2);
            }

            packets.Sort(new PacketComparer());

            for(int i = 0; i < packets.Count; i++)
            {
                Packet packet = packets[i];
                if (packet.Divider)
                {
                    total *= (i + 1);
                }
            }

            return total.ToString();
        }
    }

    public class PacketComparer : IComparer<object>
    {
        public int Compare(object? x, object? y)
        {
            Packet packet1 = x as Packet;
            Packet packet2 = y as Packet;

            PacketPair pair = new(packet1, packet2);
            if (pair.Compare())
            {
                return -1;
            }
            else
            {
                return 1;
            }
        }
    }

    public class PacketPair
    {
        public Packet Packet1 { get; }
        public Packet Packet2 { get; }

        public PacketPair(string packet1, string packet2, bool dividers = false)
        {
            Packet1 = GetPacket(packet1);
            Packet1.Divider = dividers;
            Packet2 = GetPacket(packet2);
            Packet2.Divider = dividers;
        }
        public PacketPair(Packet packet1, Packet packet2)
        {
            Packet1 = packet1;
            Packet2 = packet2;
        }

        public Packet GetPacket(string packet)
        {
            List<object> items = [];

            Packet root = new();
            Packet walker = root;
            for(int i = 0; i < packet.Length; i++)
            {
                char c = packet[i];
                if (c == '[')
                {
                    Packet child = new();
                    child.Head = walker;
                    walker.Values.Add(child);
                    walker = child;
                }
                else if (c == ']')
                {
                    walker = walker.Head;
                }
                else if (c != ',') //it's a number
                {
                    if (c == '1')
                    {
                        if (i + 1 < packet.Length && packet[i + 1] == '0')
                        {
                            walker.Values.Add(':'); //: has a higher value than 9
                            i++;
                        }
                        else
                        {
                            walker.Values.Add(packet[i]);
                        }
                    }
                    else
                    {
                        walker.Values.Add(packet[i]);
                    }
                }
            }

            return root.Values[0] as Packet;
        }

        public bool Compare()
        {
            object[] p1 = new object[Packet1.Values.Count];
            object[] p2 = new object[Packet2.Values.Count];

            Packet1.Values.CopyTo(p1);
            Packet2.Values.CopyTo(p2);

            int result = Compare(Packet1.Values, Packet2.Values);

            Packet1.Values = p1.ToList();
            Packet2.Values = p2.ToList();

            if (result >= 0)
            {
                return true;
            }

            return false;
        }

        public int Compare(List<object> packet1, List<object> packet2)
        {
            for(int i = 0; i < packet1.Count; i++)
            {
                if (i >= packet2.Count)
                {
                    return -1; //right ran out of items
                }

                if (packet1[i] is char c1 && packet2[i] is char c2)
                {
                    if (c1 < c2)
                    {
                        return 1;
                    }
                    else if (c1 > c2)
                    {
                        return -1;
                    }
                }
                else if (packet1[i] is Packet p1 && packet2[i] is Packet p2)
                {
                    int result = Compare(p1.Values, p2.Values);
                    if (result == 1 || result == -1)
                    {
                        return result;
                    }
                }
                else if (packet1[i] is Packet)
                {
                    packet2[i] = new Packet() { Values = [packet2[i]] };
                    i--; //run it again
                }
                else if (packet2[i] is Packet)
                {
                    packet1[i] = new Packet() { Values = [packet1[i]] };
                    i--; //run it again
                }
                else
                {
                    string debug = "now how did we get here...";
                }
            }

            if (packet1.Count == packet2.Count)
            {
                return 0;
            }
            else
            {
                return 1; //left ran out first
            }
        }
    }

    public class Packet
    {
        public Packet Head;
        public bool Divider { get; set; }
        public List<object> Values { get; set; } = [];
    }
}