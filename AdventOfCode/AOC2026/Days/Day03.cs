namespace AOC2026.Days
{
    public class Day03
    {
        public struct XAndY
        {
            public XAndY(int x, int y)
            {
                this.x = x;
                this.y = y;
                this.initialized = true;
            }
            public int x = -1;
            public int y = -1;
            public bool initialized = false;
        }

        public struct Square
        {
            public Square(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4)
            {
                this.x1 = x1;
                this.y1 = y1;
                this.x2 = x2;
                this.y2 = y2;
                this.x3 = x3;
                this.y3 = y3;
                this.x4 = x4;
                this.y4 = y4;
            }
            public int x1;
            public int y1;
            public int x2;
            public int y2;
            public int x3;
            public int y3;
            public int x4;
            public int y4;            
        }
        public struct SquareSecond
        {
            public SquareSecond(List<XAndY> coordinates)
            {
                this.coordinates = coordinates;
            }            
            public List<XAndY> coordinates;
        }
        public static string SolvePart1(string input)
        {
            var lines = Helpers.ReadLines(input);
            List <XAndY> positions = new List<XAndY>();
            List <Square> squares = new List<Square>();

            for (int y = 0; y < lines.Count(); y++)
            {
                for (int x = 0; x < lines[y].Count(); x++)
                {
                    if (lines[y][x] == '#')
                    {
                        positions.Add(new XAndY(x, y));

                    }
                }
            }

            foreach (var topLeft in positions)
            {
                var positionsBottomLeft = positions.Where(p => p.y > topLeft.y && p.x == topLeft.x);

                var positionsTopRight = positions.Where(p => p.y == topLeft.y && p.x > topLeft.x);
                List<XAndY> positionsBottomRight = new List<XAndY>();

                foreach (var topRight in positionsTopRight)
                {
                    positionsBottomRight = positions.Where(p => p.y > topRight.y && p.x == topRight.x).ToList();
                    foreach (var bottomLeft in positionsBottomLeft)
                    {

                        XAndY bottomRight = positionsBottomRight.FirstOrDefault(p => p.y == bottomLeft.y);
                        if (bottomRight.initialized)
                        {
                            if (topRight.x - topLeft.x == bottomLeft.y - topLeft.y)
                            {
                                squares.Add(new Square(topLeft.x, topLeft.y, topRight.x, topRight.y, bottomLeft.x, bottomLeft.y, bottomRight.x, bottomRight.y));
                            }
                        }
                    }
                }


            }

            var result = squares.Distinct().Count().ToString();

            return result;
        }

        public static string SolvePart2(string input)
        {
            var lines = Helpers.ReadLines(input);
            List<XAndY> positions = new List<XAndY>();
            List<Square> squares = new List<Square>();

            for (int y = 0; y < lines.Count(); y++)
            {
                for (int x = 0; x < lines[y].Count(); x++)
                {
                    if (lines[y][x] == '#')
                    {
                        positions.Add(new XAndY(x, y));

                    }
                }
            }

            foreach (var topLeft in positions)
            {
                foreach (var topRight in positions.Where(p => p.x > topLeft.x && p.y >= topLeft.y))
                {
                    var xDiff = topRight.x - topLeft.x;
                    var yDiff = topRight.y - topLeft.y;
                    
                    var testX = topRight.x - topLeft.x;

                    var bottomLeft = new XAndY(topLeft.x - yDiff, topLeft.y + xDiff);
                    var bottomRight = new XAndY(topRight.x - yDiff, topRight.y + xDiff);
                    if(positions.Contains(bottomRight) && positions.Contains(bottomLeft))
                    {
                        squares.Add(new Square(topLeft.x, topLeft.y, topRight.x, topRight.y, bottomLeft.x, bottomLeft.y, bottomRight.x, bottomRight.y));

                    }

                }
            }

            return squares.Count().ToString();
        }
    }
}
