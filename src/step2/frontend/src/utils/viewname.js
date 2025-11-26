const VIEWNAME_KEY = 'social-comments-viewname';

export const getViewname = () => {
  return localStorage.getItem(VIEWNAME_KEY);
};

export const setViewname = (viewname) => {
  localStorage.setItem(VIEWNAME_KEY, viewname);
};

export const clearViewname = () => {
  localStorage.removeItem(VIEWNAME_KEY);
};

export const promptForViewname = () => {
  const existingViewname = getViewname();
  if (existingViewname) {
    return existingViewname;
  }

  const viewname = prompt('Please enter your display name for comments:');
  if (viewname && viewname.trim()) {
    setViewname(viewname.trim());
    return viewname.trim();
  }

  return null;
};
