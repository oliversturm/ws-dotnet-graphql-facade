import { useState, useEffect, useRef } from "react";
import { useQuery, useApolloClient, gql } from "@apollo/client";
import {
	registerContext,
	unregisterContext,
	createComment,
	saveComment,
	sendEditingUpdate,
	cancelEditing,
	onCommentCreated,
	onCommentUpdated,
	onCommentEditing,
	onCommentEditingCancel,
	offCommentCreated,
	offCommentUpdated,
	offCommentEditing,
	offCommentEditingCancel,
} from "../utils/socialCommentsSocket.js";
import { promptForViewname } from "../utils/viewname.js";

const GET_COMMENTS = gql`
	query GetSocialCommentsByContext($context: String!) {
		socialCommentsByContext(context: $context) {
			id
			context
			viewname
			comment
			color
			createdAt
			updatedAt
		}
	}
`;

const CommentBubble = ({
	comment,
	onEdit,
	onSave,
	onCancel,
	isEditing,
	editingByOthers,
}) => {
	const [editText, setEditText] = useState(comment.comment);
	const textareaRef = useRef(null);
	const debounceRef = useRef(null);

	// Reset edit text when comment changes or editing state changes
	useEffect(() => {
		if (!isEditing) {
			setEditText(comment.comment);
			if (debounceRef.current) {
				clearTimeout(debounceRef.current);
			}
		}
	}, [isEditing, comment.comment]);

	// Update edit text when receiving live updates from others (only when not editing ourselves)
	useEffect(() => {
		if (editingByOthers && !isEditing) {
			setEditText(editingByOthers);
		}
	}, [editingByOthers, isEditing]);

	const handleClick = () => {
		if (!isEditing) {
			onEdit(comment.id);
		}
	};

	const handleChange = (e) => {
		const newValue = e.target.value;
		setEditText(newValue);

		// Debounce live updates
		if (debounceRef.current) {
			clearTimeout(debounceRef.current);
		}

		debounceRef.current = setTimeout(() => {
			sendEditingUpdate(comment.context, comment.id, newValue);
		}, 300);
	};

	const handleSave = (e) => {
		e?.stopPropagation();
		if (debounceRef.current) {
			clearTimeout(debounceRef.current);
		}
		onSave(comment.id, editText);
	};

	const handleCancel = (e) => {
		e?.stopPropagation();
		if (debounceRef.current) {
			clearTimeout(debounceRef.current);
		}
		setEditText(comment.comment);
		onCancel();
	};

	return (
		<div
			className="p-3 rounded-lg mb-3 cursor-pointer transition-shadow hover:shadow-md"
			style={{ backgroundColor: comment.color }}
			onClick={handleClick}
		>
			<div className="text-xs font-semibold text-white mb-1 opacity-90">
				{comment.viewname}
			</div>
			{isEditing ? (
				<div>
					<textarea
						ref={textareaRef}
						value={editText}
						onChange={handleChange}
						className="w-full p-2 text-sm rounded border-2 border-white resize-none"
						rows={3}
						autoFocus
					/>
					<div className="mt-2 flex gap-2">
						<button
							onClick={handleSave}
							className="px-3 py-1 bg-white text-gray-800 text-xs font-medium rounded hover:bg-gray-100"
						>
							Save
						</button>
						<button
							onClick={handleCancel}
							className="px-3 py-1 bg-gray-200 text-gray-800 text-xs font-medium rounded hover:bg-gray-300"
						>
							Cancel
						</button>
					</div>
				</div>
			) : (
				<div className="text-sm text-white whitespace-pre-wrap">
					{editingByOthers ?? comment.comment}
				</div>
			)}
			{editingByOthers && !isEditing && (
				<div className="text-xs text-white opacity-75 mt-1 italic">
					Being edited by someone else...
				</div>
			)}
		</div>
	);
};

const CommentsPanel = ({ context, title = "Social (Internal) Comments" }) => {
	const [comments, setComments] = useState([]);
	const [editingCommentId, setEditingCommentId] = useState(null);
	const [liveEdits, setLiveEdits] = useState({});
	const [newCommentText, setNewCommentText] = useState("");
	const previousEditingCommentIdRef = useRef(null);
	const previousContextRef = useRef(context);
	const isSavingRef = useRef(false);
	const client = useApolloClient();

	// Fetch existing comments from GraphQL
	const { data, refetch } = useQuery(GET_COMMENTS, {
		variables: { context },
		skip: !context,
	});

	// Initialize comments from GraphQL response
	useEffect(() => {
		if (data?.socialCommentsByContext) {
			setComments(data.socialCommentsByContext);
		}
	}, [data]);

	// Clear editing state when context changes
	useEffect(() => {
		// Send cancel event for any comment being edited when context changes
		// Use the PREVIOUS context to send to the right room
		if (
			previousEditingCommentIdRef.current &&
			previousContextRef.current &&
			context !== previousContextRef.current
		) {
			cancelEditing(
				previousContextRef.current,
				previousEditingCommentIdRef.current,
			);
		}
		previousContextRef.current = context;
		setEditingCommentId(null);
		setLiveEdits({});
		previousEditingCommentIdRef.current = null;
	}, [context]);

	// Track editing state changes and send cancel events
	useEffect(() => {
		// If we stopped editing a comment (and didn't just save it), send cancel
		if (
			previousEditingCommentIdRef.current &&
			!editingCommentId &&
			context &&
			!isSavingRef.current
		) {
			cancelEditing(context, previousEditingCommentIdRef.current);
		}
		// Reset the saving flag
		isSavingRef.current = false;
		previousEditingCommentIdRef.current = editingCommentId;
	}, [editingCommentId, context]);

	// Register socket.io context and handle real-time updates
	useEffect(() => {
		if (!context) return;

		registerContext(context);

		const handleCommentCreated = (comment) => {
			setComments((prev) => [...prev, comment]);

			// Update Apollo cache
			client.cache.updateQuery(
				{ query: GET_COMMENTS, variables: { context } },
				(data) => {
					if (!data) return { socialCommentsByContext: [comment] };
					return {
						socialCommentsByContext: [...data.socialCommentsByContext, comment],
					};
				},
			);
		};

		const handleCommentUpdated = (comment) => {
			// Update the comment in the list first
			setComments((prev) =>
				prev.map((c) => (c.id === comment.id ? comment : c)),
			);
			// Clear editing state
			setEditingCommentId(null);
			// Clear live edits for this comment
			setLiveEdits((prev) => {
				const updated = { ...prev };
				delete updated[comment.id];
				return updated;
			});

			// Update Apollo cache
			client.cache.updateQuery(
				{ query: GET_COMMENTS, variables: { context } },
				(data) => {
					if (!data) return data;
					return {
						socialCommentsByContext: data.socialCommentsByContext.map((c) =>
							c.id === comment.id ? comment : c,
						),
					};
				},
			);
		};

		const handleCommentEditing = ({ commentId, comment }) => {
			setLiveEdits((prev) => ({
				...prev,
				[commentId]: comment,
			}));
		};

		const handleCommentEditingCancel = ({ commentId }) => {
			setLiveEdits((prev) => {
				const updated = { ...prev };
				delete updated[commentId];
				return updated;
			});
		};

		// Register context-specific event listeners
		onCommentCreated(context, handleCommentCreated);
		onCommentUpdated(context, handleCommentUpdated);
		onCommentEditing(context, handleCommentEditing);
		onCommentEditingCancel(context, handleCommentEditingCancel);

		return () => {
			// Unregister context-specific event listeners
			offCommentCreated(context, handleCommentCreated);
			offCommentUpdated(context, handleCommentUpdated);
			offCommentEditing(context, handleCommentEditing);
			offCommentEditingCancel(context, handleCommentEditingCancel);
			unregisterContext(context);
		};
	}, [context]);

	const handleNewComment = () => {
		const viewname = promptForViewname();
		if (!viewname) {
			alert("Please enter a viewname to create comments");
			return;
		}

		if (!newCommentText.trim()) {
			alert("Please enter a comment");
			return;
		}

		createComment(context, viewname, newCommentText.trim());
		setNewCommentText("");
	};

	const handleEdit = (commentId) => {
		setEditingCommentId(commentId);
	};

	const handleCancel = () => {
		setEditingCommentId(null);
	};

	const handleSave = (commentId, text) => {
		isSavingRef.current = true;
		saveComment(context, commentId, text);
	};

	if (!context) {
		return (
			<div className="bg-white shadow rounded-lg p-6">
				<h3 className="text-lg font-medium text-gray-900 mb-4">{title}</h3>
				<div className="text-gray-500">Select a row to view comments</div>
			</div>
		);
	}

	return (
		<div className="bg-white shadow rounded-lg p-6">
			<h3 className="text-lg font-medium text-gray-900 mb-4">{title}</h3>

			{/* New comment input */}
			<div className="mb-4">
				<textarea
					value={newCommentText}
					onChange={(e) => setNewCommentText(e.target.value)}
					placeholder="Add a new comment..."
					className="w-full border border-gray-300 rounded-md shadow-sm px-3 py-2 text-sm resize-none"
					rows={3}
				/>
				<button
					onClick={handleNewComment}
					className="mt-2 px-4 py-2 bg-purple-600 text-white text-sm font-medium rounded-md hover:bg-purple-700"
				>
					Add Comment
				</button>
			</div>

			{/* Comments list */}
			<div className="space-y-2">
				{comments.length === 0 ? (
					<div className="text-gray-500 text-sm">No comments yet</div>
				) : (
					comments.map((comment) => (
						<CommentBubble
							key={comment.id}
							comment={comment}
							onEdit={handleEdit}
							onSave={handleSave}
							onCancel={handleCancel}
							isEditing={editingCommentId === comment.id}
							editingByOthers={liveEdits[comment.id]}
						/>
					))
				)}
			</div>
		</div>
	);
};

export default CommentsPanel;
