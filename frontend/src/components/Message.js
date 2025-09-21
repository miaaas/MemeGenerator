import React from 'react';

const Message = ({ error, success, onClear }) => {
  if (error) {
    return (
      <div className="error">
        {error}
        <button 
          onClick={onClear} 
          style={{ float: 'right', background: 'none', border: 'none', cursor: 'pointer' }}
        >
          ×
        </button>
      </div>
    );
  }

  if (success) {
    return (
      <div className="success">
        {success}
        <button 
          onClick={onClear} 
          style={{ float: 'right', background: 'none', border: 'none', cursor: 'pointer' }}
        >
          ×
        </button>
      </div>
    );
  }

  return null;
};

export default Message;
