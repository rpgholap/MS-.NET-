package com.rationportal.controller;

import com.rationportal.dto.LoginRequest;
import com.rationportal.dto.RegisterRequest;
import com.rationportal.enums.UserRole;
import com.rationportal.enums.UserStatus;
import com.rationportal.model.User;
import com.rationportal.repository.UserRepository;
import jakarta.validation.Valid;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.server.ResponseStatusException;

import java.util.HashMap;
import java.util.Map;

@RestController
@RequestMapping("/api/Auth")
public class AuthController {
    private final UserRepository userRepository;

    public AuthController(UserRepository userRepository) {
        this.userRepository = userRepository;
    }

    @PostMapping("/register")
    public Map<String, Object> register(@Valid @RequestBody RegisterRequest request) {
        if (userRepository.findByEmail(request.getEmail()).isPresent()) {
            throw new ResponseStatusException(HttpStatus.BAD_REQUEST, "Email already exists");
        }

        UserStatus status = request.getRole() == UserRole.SHOPKEEPER
            ? UserStatus.INACTIVE
            : UserStatus.ACTIVE;

        User user = new User();
        user.setName(request.getName());
        user.setEmail(request.getEmail());
        user.setPassword(request.getPassword());
        user.setRole(request.getRole());
        user.setStatus(status);

        userRepository.save(user);

        Map<String, Object> response = new HashMap<>();
        response.put("message", "Registration successful");
        response.put("user", toUserResponse(user));
        return response;
    }

    @PostMapping("/login")
    public Map<String, Object> login(@Valid @RequestBody LoginRequest request) {
        User user = userRepository.findByEmail(request.getEmail())
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.UNAUTHORIZED, "Invalid email or password"));

        if (!user.getPassword().equals(request.getPassword())) {
            throw new ResponseStatusException(HttpStatus.UNAUTHORIZED, "Invalid email or password");
        }

        if (user.getStatus() == UserStatus.SUSPENDED) {
            throw new ResponseStatusException(HttpStatus.UNAUTHORIZED, "Your account has been suspended. Contact admin.");
        }

        if (user.getStatus() == UserStatus.INACTIVE && user.getRole() != UserRole.CITIZEN) {
            throw new ResponseStatusException(HttpStatus.UNAUTHORIZED, "Your account is pending approval");
        }

        Map<String, Object> response = new HashMap<>();
        response.put("message", "Login successful");
        response.put("token", String.valueOf(user.getId()));
        response.put("user", toUserResponse(user));
        return response;
    }

    private Map<String, Object> toUserResponse(User user) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("userId", user.getId());
        payload.put("name", user.getName());
        payload.put("email", user.getEmail());
        payload.put("role", user.getRole().name());
        payload.put("status", user.getStatus().getLabel());
        return payload;
    }
}
