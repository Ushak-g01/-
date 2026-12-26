public class ValveLock
{
    public struct Result
    {
        public bool Ok;
        public int SteamDamage;
        public bool Finished;
        public int Progress;
    }

    private static readonly string[] Sequence = { "left", "right", "both" };
    private int _progress;
    private bool _solved;

    public Result Press(string valve)
    {
        if (_solved) return new Result { Ok = true, SteamDamage = 0, Finished = true, Progress = 3 };

        if (valve == Sequence[_progress])
        {
            _progress++;
            if (_progress >= Sequence.Length)
            {
                _solved = true;
                return new Result { Ok = true, SteamDamage = 0, Finished = true, Progress = 3 };
            }
            return new Result { Ok = true, SteamDamage = 0, Finished = false, Progress = _progress };
        }

        _progress = 0;
        return new Result { Ok = false, SteamDamage = 10, Finished = false, Progress = 0 };
    }
}
