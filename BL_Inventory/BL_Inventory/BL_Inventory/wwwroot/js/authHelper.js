window.authHelper = {
    login: async function (url, payload) {
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            credentials: 'same-origin',
            body: JSON.stringify(payload)
        });

        let data = null;
        try {
            data = await response.json();
        } catch {
            // Ignore if response body is empty
        }

        if (typeof data === 'object' && data !== null) {
            return {
                isSuccess: data.isSuccess ?? response.ok,
                errorMessage: data.errorMessage ?? (response.ok ? null : 'Invalid email or password.'),
                requiresEmailVerification: data.requiresEmailVerification ?? false
            };
        }

        return {
            isSuccess: response.ok,
            errorMessage: response.ok ? null : 'Invalid email or password.',
            requiresEmailVerification: false
        };
    },

    register: async function (url, payload) {
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            credentials: 'same-origin',
            body: JSON.stringify(payload)
        });

        let data = null;
        try {
            data = await response.json();
        } catch {
            // Ignore if response body is empty
        }

        if (typeof data === 'object' && data !== null) {
            return {
                isSuccess: data.isSuccess ?? response.ok,
                errorMessage: data.errorMessage ?? (response.ok ? null : 'Registration failed.')
            };
        }

        return {
            isSuccess: response.ok,
            errorMessage: response.ok ? null : 'Registration failed.'
        };
    },

    logout: async function (url) {
        const response = await fetch(url, {
            method: 'POST',
            credentials: 'same-origin'
        });

        return response.ok;
    },

    updateProfile: async function (url, payload) {
        const response = await fetch(url, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json'
            },
            credentials: 'same-origin',
            body: JSON.stringify(payload)
        });

        return response.ok;
    },

    deleteAccount: async function (url, payload) {
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            credentials: 'same-origin',
            body: JSON.stringify(payload)
        });

        let data = null;
        try {
            data = await response.json();
        } catch {
            // Ignore if response body is empty
        }

        if (typeof data === 'object' && data !== null) {
            return {
                isSuccess: data.isSuccess ?? response.ok,
                errorMessage: data.errorMessage ?? (response.ok ? null : 'Failed to delete account.')
            };
        }

        return {
            isSuccess: response.ok,
            errorMessage: response.ok ? null : 'Failed to delete account.'
        };
    }

};
