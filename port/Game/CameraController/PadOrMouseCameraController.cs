using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace IceBreaker.CameraController
{
#if !XBOX
    /// <summary>
    /// Port (2026-12): player 1's camera. The 2008 PC build gave it to the Xbox controller
    /// only, so with keyboard and mouse there was no camera control at all. This uses the
    /// controller when one is connected (unchanged), and the mouse camera otherwise
    /// (left-drag orbits, right-drag zooms), as players 2-4 already had.
    /// </summary>
    public class PadOrMouseCameraController : ICameraController
    {
        private readonly PlayerIndex index;
        private readonly XBoxCameraController pad;
        private readonly MouseCameraController mouse = new MouseCameraController();
        private ICameraController active;

        public PadOrMouseCameraController(PlayerIndex index)
        {
            this.index = index;
            pad = new XBoxCameraController(index);
            active = pad;
        }

        public float Theta => active.Theta;
        public float Phi => active.Phi;
        public float Distance => active.Distance;

        public void Update()
        {
            active = GamePad.GetState(index).IsConnected ? pad : mouse;
            active.Update();
        }
    }
#endif
}
