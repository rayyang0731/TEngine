using System;
using System.Collections.Generic;

using UnityEngine;

namespace GameLogic.Kiwi
{
	/// <summary>
	/// 有限状态机
	/// </summary>
	public class FiniteStateMachine
	{
		/// <summary>
		/// 黑板数据
		/// </summary>
		/// <remarks>
		/// 通过黑板数据可以在不同的状态节点之间传递数据
		/// </remarks>
		private readonly Dictionary<string, object> _blackboard = new(100);

		/// <summary>
		/// 全部节点列表
		/// </summary>
		/// <remarks>
		/// 通过节点名称来获取对应的节点
		/// </remarks>
		private readonly Dictionary<string, IStateNode> _nodes = new(100);

		/// <summary>
		/// 当前运行的节点
		/// </summary>
		/// <remarks>
		/// 运行状态机时，当前正在运行的节点
		/// </remarks>
		private IStateNode _curNode;

		/// <summary>
		/// 上一个运行的节点
		/// </summary>
		/// <remarks>
		/// 运行状态机时，上一个运行的节点
		/// </remarks>
		private IStateNode _preNode;

		/// <summary>
		/// 状态机持有者
		/// </summary>
		public object Owner { private set; get; }

		/// <summary>
		/// 当前运行的节点名称
		/// </summary>
		public string CurrentNode => _curNode != null ? _curNode.GetType().FullName : string.Empty;

		/// <summary>
		/// 之前运行的节点名称
		/// </summary>
		public string PreviousNode => _preNode != null ? _preNode.GetType().FullName : string.Empty;

		/// <summary>
		/// 私有构造函数，防止直接实例化
		/// </summary>
		private FiniteStateMachine() { }

		/// <summary>
		/// 构造函数，初始化状态机持有者
		/// </summary>
		/// <param name="owner">状态机的持有者</param>
		public FiniteStateMachine(object owner)
		{
			Owner = owner;
		}

		/// <summary>
		/// 更新状态机
		/// </summary>
		public void Update()
		{
			_curNode?.OnUpdate();
		}

		/// <summary>
		/// 启动状态机
		/// </summary>
		/// <exception cref="Exception">如果入口节点未设置，则抛出异常</exception>
		public void Run()
		{
			if (_curNode != null)
				Run(_curNode.GetType().FullName);
			else
				throw new("入口节点未设置 !");
		}

		/// <summary>
		/// 启动状态机，指定入口节点类型
		/// </summary>
		/// <typeparam name="TNode">入口节点的类型</typeparam>
		public void Run< TNode >() where TNode : IStateNode
		{
			var nodeType = typeof(TNode);
			var nodeName = nodeType.FullName;
			Run(nodeName);
		}

		/// <summary>
		/// 启动状态机，指定入口节点类型
		/// </summary>
		/// <param name="entryNode">入口节点的类型</param>
		public void Run(Type entryNode)
		{
			var nodeName = entryNode.FullName;
			Run(nodeName);
		}

		/// <summary>
		/// 启动状态机，指定入口节点名称
		/// </summary>
		/// <param name="entryNode">入口节点的名称</param>
		/// <exception cref="Exception">如果未找到入口节点，则抛出异常</exception>
		public void Run(string entryNode)
		{
			_curNode = TryGetNode(entryNode);
			_preNode = _curNode;

			if (_curNode == null)
				throw new($"未找到入口节点: {entryNode}");

			_curNode.OnEnter();
		}

		/// <summary>
		/// 添加一个状态节点
		/// </summary>
		/// <typeparam name="TNode">要添加的节点类型</typeparam>
		public void AddNode< TNode >() where TNode : IStateNode
		{
			var nodeType  = typeof(TNode);
			var stateNode = Activator.CreateInstance(nodeType) as IStateNode;
			AddNode(stateNode);
		}

		/// <summary>
		/// 添加一个状态节点
		/// </summary>
		/// <param name="stateNode">要添加的节点实例</param>
		/// <exception cref="ArgumentNullException">如果节点为空，则抛出异常</exception>
		public void AddNode(IStateNode stateNode)
		{
			if (stateNode == null)
				throw new ArgumentNullException();

			var nodeType = stateNode.GetType();
			var nodeName = nodeType.FullName;

			if (nodeName != null && _nodes.ContainsKey(nodeName) == false)
			{
				stateNode.OnCreate(this);
				_nodes.Add(nodeName, stateNode);
			}
			else
			{
				Debug.LogError($"状态节点已经存在 : {nodeName}");
			}
		}

		/// <summary>
		/// 切换状态节点
		/// </summary>
		/// <typeparam name="TNode">目标节点的类型</typeparam>
		public void ChangeState< TNode >() where TNode : IStateNode
		{
			var nodeType = typeof(TNode);
			var nodeName = nodeType.FullName;
			ChangeState(nodeName);
		}

		/// <summary>
		/// 切换状态节点
		/// </summary>
		/// <param name="nodeType">目标节点的类型</param>
		public void ChangeState(Type nodeType)
		{
			var nodeName = nodeType.FullName;
			ChangeState(nodeName);
		}

		/// <summary>
		/// 切换状态节点
		/// </summary>
		/// <param name="nodeName">目标节点的名称</param>
		/// <exception cref="ArgumentNullException">如果节点名称为空，则抛出异常</exception>
		public void ChangeState(string nodeName)
		{
			if (string.IsNullOrEmpty(nodeName))
				throw new ArgumentNullException();

			var node = TryGetNode(nodeName);

			if (node == null)
			{
				Debug.LogError($"无法找到状态节点 : {nodeName}");

				return;
			}

			Debug.Log($"{_curNode.GetType().FullName} --> {node.GetType().FullName}");

			_preNode = _curNode;
			_curNode.OnExit();
			_curNode = node;
			_curNode.OnEnter();
		}

		/// <summary>
		/// 设置黑板数据
		/// </summary>
		/// <param name="key">数据的键</param>
		/// <param name="value">数据的值</param>
		public void SetBlackboardValue(string key, object value)
		{
			_blackboard[key] = value;
		}

		/// <summary>
		/// 获取黑板数据
		/// </summary>
		/// <param name="key">数据的键</param>
		/// <returns>对应的值，如果未找到则返回 null</returns>
		public object GetBlackboardValue(string key)
		{
			if (_blackboard.TryGetValue(key, out var value))
			{
				return value;
			}

			Debug.LogWarning($"未找到黑板数据 : {key}");

			return null;
		}

		/// <summary>
		/// 尝试获取节点
		/// </summary>
		/// <param name="nodeName">节点名称</param>
		/// <returns>对应的节点实例，如果未找到则返回 null</returns>
		private IStateNode TryGetNode(string nodeName)
		{
			_nodes.TryGetValue(nodeName, out var result);

			return result;
		}
	}
}
