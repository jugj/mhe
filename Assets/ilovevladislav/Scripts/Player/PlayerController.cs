using PlatformerController2D.Runtime.Scripts.Input;
using PlatformerController2D.Runtime.Scripts.PhysicalModules;
using PlatformerController2D.Runtime.Scripts.StateMachine.PlayerStateMachine.StateMachineFactory;
using PlatformerController2D.Runtime.Scripts.Systems;
using System.Collections;
using UnityEngine;

namespace PlatformerController2D.Runtime.Scripts.Player
{
	public class PlayerController : MonoBehaviour
	{
		[Header("References")]
		[SerializeField] private InputReader inputReader;
		[SerializeField] private PlayerControllerStats playerControllerStats;
		[SerializeField] private ColliderSpriteResizer colliderSpriteResizer;
		[SerializeField] private PhysicsHandler2D physicsHandler2D;
		[SerializeField] private CollisionsChecker collisionsChecker;

		[SerializeField] private Animator animator;
	
		[SerializeField] private Transform transformForTurn;
		private Coroutine _slidingCoroutine;
		private float _normalWalkDeceleration = 150f;
		private float _normalRunDeceleration = 150f;
		private AnimationController _animationController;
		private TurnChecker _turnChecker;
		private PlayerTimerRegistry _playerTimerRegistry;
		private MovementLogic _movementLogic;
	
		private PlayerModulesFactory _playerModulesFactory;
		private PlayerModules _playerModules;
	
		private StateMachine.StateMachine _stateMachine;
		private PlayerStateMachineFactory _stateMachineFactory;

	
		private void Awake()
		{

			_turnChecker = new TurnChecker(transformForTurn);
		
			collisionsChecker.IsFacingRight = () => _turnChecker.IsFacingRight; 
		
			_playerTimerRegistry = new PlayerTimerRegistry(playerControllerStats);
			_movementLogic = new MovementLogic(playerControllerStats);
		
			_animationController = new AnimationController(animator);
		
			_playerModulesFactory  = new PlayerModulesFactory();
			_playerModules = _playerModulesFactory.CreateModules(playerControllerStats, collisionsChecker, _playerTimerRegistry, _turnChecker, colliderSpriteResizer);

			InitializeStateMachine();
		}
	
		private void InitializeStateMachine()
		{
			_stateMachineFactory = new PlayerStateMachineFactory(
				inputReader,
				playerControllerStats,
				physicsHandler2D,
				_turnChecker,
				collisionsChecker,
				_playerTimerRegistry,
				_animationController,
				_movementLogic,
				_playerModules
			);

			_stateMachine = _stateMachineFactory.CreateStateMachine();
		}
	
		private void Update() 
		{
			_stateMachine.Update();

			HandleTimers();
		}

		private void FixedUpdate()
		{
			_stateMachine.FixedUpdate();
		
			// Debug.Log(physicsHandler2D.GetVelocity().x);
		}

		private void LateUpdate()
		{
			inputReader.ResetFrameStates();
		
		}

		private void HandleTimers() 
		{
			_playerTimerRegistry.UpdateAll();
		}

		public void ActivateSliding(float duration)
{
if (_slidingCoroutine != null)
{
StopCoroutine(_slidingCoroutine);
}
_slidingCoroutine = StartCoroutine(SlidingRoutine(duration));
}
private IEnumerator SlidingRoutine(float duration)
{
float originalWalkDeceleration = playerControllerStats.WalkDeceleration;
float originalRunDeceleration = playerControllerStats.RunDeceleration;
playerControllerStats.WalkDeceleration = 2f;
playerControllerStats.RunDeceleration = 2f;
yield return new WaitForSecondsRealtime(duration);
playerControllerStats.WalkDeceleration = originalWalkDeceleration;
playerControllerStats.RunDeceleration = originalRunDeceleration;
_slidingCoroutine = null;
}

private void OnDisable()
{
playerControllerStats.WalkDeceleration = _normalWalkDeceleration;
playerControllerStats.RunDeceleration = _normalRunDeceleration;
}
	
	}
}