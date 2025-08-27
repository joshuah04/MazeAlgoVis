public class Wall
{
    public Cell cell1;
    public Cell cell2;
    public WallOrientation orientation;

    public Wall(Cell cell1, Cell cell2, WallOrientation orientation)
    {
        this.cell1 = cell1;
        this.cell2 = cell2;
        this.orientation = orientation;
    }
}

public enum WallOrientation
{
    Horizontal,
    Vertical
}