using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeConsoleGame
{
    public class Player
    {
        public Player()
        {
            _playerPartsPositions = new List<int[]>();

        }

        private List<int[]> _playerPartsPositions;
        public enum Direction { left, up, right, down }
        private Direction _direction;
        private bool _isDead;


        private void UpdateBodyPartsPosition(int numberOfPlayerParts)
        {
            if (numberOfPlayerParts > 1)
            {
                for (int i = numberOfPlayerParts; i > 1; i--)
                {
                    _playerPartsPositions[i - 1] = _playerPartsPositions[i - 2];
                }
            }
        }

        public void UpdateAllPlayerPosition()
        {
            int[] tempPosition = _playerPartsPositions.ElementAt(0);
            int tempXposition = tempPosition[0];
            int tempYposition = tempPosition[1];
            int[] newPosition = new int[2];

            switch (_direction)
            {
                case Direction.left:

                    UpdateBodyPartsPosition(_playerPartsPositions.Count());

                    newPosition[0] = tempXposition - 1;
                    newPosition[1] = tempYposition;
                    _playerPartsPositions[0] = newPosition;
                    break;

                case Direction.up:

                    UpdateBodyPartsPosition(_playerPartsPositions.Count());

                    newPosition[0] = tempXposition;
                    newPosition[1] = tempYposition - 1;
                    _playerPartsPositions[0] = newPosition;
                    break;

                case Direction.right:

                    UpdateBodyPartsPosition(_playerPartsPositions.Count());

                    newPosition[0] = tempXposition + 1;
                    newPosition[1] = tempYposition;
                    _playerPartsPositions[0] = newPosition;
                    break;

                case Direction.down:

                    UpdateBodyPartsPosition(_playerPartsPositions.Count());

                    newPosition[0] = tempXposition;
                    newPosition[1] = tempYposition + 1;
                    _playerPartsPositions[0] = newPosition;

                    break;
            }

        }
    }
}
