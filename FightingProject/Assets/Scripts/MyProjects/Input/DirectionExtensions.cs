
using System.Xml;

public static class DirectionExtensions
{
    //歩行入力
    public static bool IsHorizontal(this Direction direction)
    {
        return direction == Direction.Left || direction == Direction.Right;
    }

    //しゃがみ入力
    public static bool IsDown(this Direction direction)
    {
        return direction == Direction.Down || direction == Direction.DownLeft || direction == Direction.DownRight;
    }


    //左右を反転した方向を返す(テンキー配置の左列と右列を入れ替える)
    public static Direction Mirror(this Direction direction)
    {
       switch(direction)
        {
            case Direction.Left:      return Direction.Right;
            case Direction.Right:     return Direction.Left;
            case Direction.UpLeft:    return Direction.UpRight;
            case Direction.UpRight:   return Direction.UpLeft;
            case Direction.DownLeft:  return Direction.DownRight;
            case Direction.DownRight: return Direction.DownLeft;
            default:                  return direction;
        }
    }
}
