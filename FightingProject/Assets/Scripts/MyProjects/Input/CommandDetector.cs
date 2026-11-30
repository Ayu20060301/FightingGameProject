using UnityEngine;
using System.Collections.Generic;

public class CommandDetector
{

    private struct Entry
    {
        public Direction dir;
        public int tick;
    }

    private const int MaxHistory = 60;

    private readonly List<Entry> m_Buffer = new List<Entry>(MaxHistory);

    //コマンド受付猶予(Tick数)
    private readonly int m_CommandTicks;


    public CommandDetector(int commandTicks = 20)
    {
        m_CommandTicks = commandTicks;
    }


    public void Push(int tick,Direction direction)
    {
        if (m_Buffer.Count > 0 && m_Buffer[m_Buffer.Count - 1].dir == direction) return;

        if(m_Buffer.Count >= MaxHistory)
        {
            m_Buffer.RemoveAt(0);
        }
        m_Buffer.Add(new Entry { dir = direction, tick = tick});
    }


    public void Clear() => m_Buffer.Clear();


    public bool Detect(IReadOnlyList<Direction> command,int currentTick,bool isFacingRight)
    {
        if (m_Buffer.Count < command.Count) return false;

        int commandIndex = command.Count - 1;

        for(int i = m_Buffer.Count - 1; i >= 0; i--)
        {
            //受付猶予を超えた古い入力は無視
            if (currentTick - m_Buffer[i].tick > m_CommandTicks) break;

            Direction expected = isFacingRight
                ? command[commandIndex]
                : command[commandIndex].Mirror();

            if (m_Buffer[i].dir != expected) continue;

            if (--commandIndex < 0)
            {
                m_Buffer.Clear();
                return true;
            }
        }

        return false;
    }
}
