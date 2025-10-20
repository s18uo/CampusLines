    const newUserBtn = document.getElementById('newUserBtn');
    const registerOptions = document.getElementById('registerOptions');
    const studentBtn = document.getElementById('studentBtn');
    const driverBtn = document.getElementById('driverBtn');

    newUserBtn.addEventListener('click', () => {
      registerOptions.classList.toggle('active');
    });

    studentBtn.addEventListener('click', () => {
        window.location.href = '@Url.Action("AddEditStudent","Student")';
    });

    driverBtn.addEventListener('click', () => {
        window.location.href = '@Url.Action("AddEditDriver","Driver")';
    });