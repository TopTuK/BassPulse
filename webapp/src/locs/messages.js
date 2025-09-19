// Ready translated locale messages
// The structure of the locale message is the hierarchical object structure with each locale as the top property

const messages = {
    en: {
      common: {
        app_name: "Bass Liner",
        author_name: "Sergey Sidorov",
        created_date: "2025",
        signin_button_title: "Login",
        logout_button_title: "Logout",
        profile_button_title: "Profile",
        project_button_title: "Projects",
        refresh_button_title: "Refresh",
      },
      home: {
        app_title: "Bass Liner: explore your favorite bass tabs",
        app_description: "AI platform for extracting bass tabs from your favorite songs"
      },
      login: {
        login_title: "Enter the Bass Liner",
        login_google: "Continue with Google",
        login_oidc: "Continue with Vas3k Club",
      },
      projects: {
        projects_label_title: "Projects",
        projects_loading_label_title: "Loading...",
        projects_error_label_title: "Error loading projects",
        new_project_button_title: "Create project",
        new_project_title: "New bass line",
        new_project_description: "Upload and analyze bass line of new song",
      },
      project: {
        create_project_title: "Create new Bass Liner porject",
        project_title_label: "Title",
        project_description_label: "Description",
      },
      vuestic: {
        dropzone: "Select audio file",
        uploadFile: "Upload file",
        fileTypeIncorrect: "File type incorrect",
        removeFile: "X",
        progressState: "loading",
        sliderValue: "",
      }
    },
  };
  
  export default messages;