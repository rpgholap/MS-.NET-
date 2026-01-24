package com.rationportal.repository;

import com.rationportal.model.RationDistributionLog;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.List;

public interface RationDistributionLogRepository extends JpaRepository<RationDistributionLog, Long> {
    List<RationDistributionLog> findByShop_IdOrderByDistributionDateDesc(Long shopId);

    List<RationDistributionLog> findByRationCard_CitizenEmailOrderByDistributionDateDesc(String citizenEmail);

    List<RationDistributionLog> findAllByOrderByDistributionDateDesc();
}
