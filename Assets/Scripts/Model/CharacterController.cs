using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.UIElements;
using UnityEngine;
using System.Collections;
using Assets.Scripts.Helpers;

namespace Assets.Scripts.Interfaces
{
    public class CharacterController : MonoBehaviour
    {
        public float MoveSpeed;
        protected Vector3 Position;
        protected bool IsMoving;
        protected Animator Animator;
        public SpriteRenderer SpriteRenderer;
        public float ConstCollision = 0.5f;

        public LayerMask SolidObjectsLayer;
        public LayerMask InteractableLayer;
        protected Transform PlayerTransform;

        //protected bool IsWalkable(Vector3 targetPos)
        //{
        //    if (Physics2D.OverlapCircle(targetPos, ConstCollision, SolidObjectsLayer | InteractableLayer) is not null)
        //        return false;
        //    return true;
        //}


        private void DrawBox(Vector2 center, Vector2 size, Color color, float duration = 1f)
        {
            Vector2 halfSize = size / 2f;
            Vector2 topLeft = center + new Vector2(-halfSize.x, halfSize.y);
            Vector2 topRight = center + new Vector2(halfSize.x, halfSize.y);
            Vector2 bottomLeft = center + new Vector2(-halfSize.x, -halfSize.y);
            Vector2 bottomRight = center + new Vector2(halfSize.x, -halfSize.y);

            Debug.DrawLine(topLeft, topRight, color, duration);
            Debug.DrawLine(topRight, bottomRight, color, duration);
            Debug.DrawLine(bottomRight, bottomLeft, color, duration);
            Debug.DrawLine(bottomLeft, topLeft, color, duration);
        }

        [SerializeField] private Vector2 collisionSize = new Vector2(1f, 1f); 
        protected bool IsWalkable(Vector3 targetPos)
        {
            Vector2 currentPos = transform.position;
            Vector2 direction = (Vector2)(targetPos - transform.position);
            float distance = direction.magnitude;
            RaycastHit2D hit = Physics2D.BoxCast(
                currentPos,
                collisionSize,
                0f,
                direction.normalized,
                distance,
                SolidObjectsLayer | InteractableLayer
            );

            DrawBox(currentPos, collisionSize, Color.green);
            DrawBox(targetPos, collisionSize, Color.blue);
            //Trajetoria:
            Vector2 halfSize = collisionSize / 2;
            Vector2[] corners =
            {
                new Vector2(-halfSize.x, -halfSize.y),
                new Vector2(-halfSize.x, halfSize.y),
                new Vector2(halfSize.x, -halfSize.y),
                new Vector2(halfSize.x, halfSize.y),
            };

            foreach (Vector2 corner in corners )
            {
                Debug.DrawLine(currentPos + corner, (Vector2)targetPos + corner, Color.yellow, 1f);
            }

            if (hit.collider != null)
            {
                Vector2 hitCenter = currentPos + direction.normalized * hit.distance;
                DrawBox(hitCenter, collisionSize, Color.red);
                Debug.Log(
                    $"Colisao: {hit.collider.name} | Ponto: {hit.point} | Distancia: {hit.distance}");
            }
            return hit.collider == null;
        }

        protected void LookAtPlayer()
        {
            AtualizarPositionMainChar();

            // Calcula a direção do jogador em relação ao NPC
            Vector3 direction = PlayerTransform.position - transform.position;

            // Normaliza a direção para um vetor de unidade (magnitude = 1)
            direction.Normalize();

            // Verifica se o NPC deve virar para a esquerda ou para a direita
            Animator.SetFloat(nameof(direction.x), direction.x);
            Animator.SetFloat(nameof(direction.y), direction.y);
        }

        protected void AtualizarPositionMainChar()
        {
            GameObject player = GameObject.FindWithTag("Player");

            if (player != null)
            {
                PlayerTransform = player.transform;
            }
            else
            {
                Debug.LogError("Feanor não encontrado na cena!");
            }
        }

        protected IEnumerator Move(Vector3 targetPos)
        {
            IsMoving = true;
            while ((targetPos - Position).sqrMagnitude > Mathf.Epsilon)
            {
                SpriteRenderer.sortingOrder = Mathf.RoundToInt(-transform.position.y * 1);
                transform.position = Vector3.MoveTowards(Position, targetPos, MoveSpeed * Time.deltaTime);
                yield return null;
            }
            Position = targetPos;
            IsMoving = false;
        }
    }
}
