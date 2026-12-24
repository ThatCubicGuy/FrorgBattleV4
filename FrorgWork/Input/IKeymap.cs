using Microsoft.Xna.Framework.Input;

namespace FrorgWork.Input;

public interface IKeymap
{
    InputState1 Translate(KeyboardState previous, KeyboardState current);
}