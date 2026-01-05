# VIỆC NHANH - USE CASE DIAGRAMS

This document visualizes the use cases for all actors in the Việc Nhanh system.

---

## Complete System Use Case Overview

```mermaid
graph TB
    subgraph system [Việc Nhanh Platform]
        direction TB
        
        subgraph auth_uc [Authentication]
            UC_Register[Register Account]
            UC_Login[Login]
            UC_Logout[Logout]
            UC_ResetPassword[Reset Password]
            UC_VerifyEmail[Verify Email/Phone]
        end
        
        subgraph jobseeker_uc [Job Seeker Use Cases]
            UC_ManageProfile[Manage Profile]
            UC_AddSkills[Add/Remove Skills]
            UC_SetAvailability[Set Availability]
            UC_SearchJobs[Search Jobs]
            UC_ViewJobDetails[View Job Details]
            UC_ApplyJob[Apply to Job]
            UC_ViewApplications[View My Applications]
            UC_CancelApplication[Cancel Application]
            UC_SubmitCCCD[Submit CCCD]
            UC_RateEmployer[Rate Employer]
        end
        
        subgraph employer_uc [Employer Use Cases]
            UC_CreateBusinessProfile[Create Business Profile]
            UC_PostJob[Post Job]
            UC_PostFlashJob[Post Flash Job]
            UC_ManageJobs[Manage Posted Jobs]
            UC_ViewCandidates[View Applicants]
            UC_AcceptCandidate[Accept Applicant]
            UC_RejectCandidate[Reject Applicant]
            UC_CompleteJob[Mark Job Completed]
            UC_SubmitBusinessDocs[Submit Business Documents]
            UC_Subscribe[Subscribe to Plan]
            UC_RateJobSeeker[Rate Job Seeker]
        end
        
        subgraph staff_uc [Staff Use Cases]
            UC_VerifyIdentity[Verify CCCD]
            UC_VerifyBusiness[Verify Business]
            UC_ViewReports[View Reports]
            UC_ResolveReport[Resolve Report]
            UC_FlagContent[Flag Suspicious Content]
        end
        
        subgraph admin_uc [Admin Use Cases]
            UC_ViewDashboard[View System Dashboard]
            UC_ManageUsers[Manage Users]
            UC_SuspendUser[Suspend User]
            UC_ManagePlans[Manage Plans]
            UC_ManageFeatures[Manage Feature Definitions]
            UC_ManageTemplates[Manage Notification Templates]
            UC_ViewAuditLogs[View Audit Logs]
        end
        
        subgraph shared_uc [Shared Use Cases]
            UC_ViewNotifications[View Notifications]
            UC_ReportContent[Report User/Job/Review]
            UC_UpdateProfile[Update Account Info]
        end
    end
    
    JobSeeker((Job Seeker))
    Employer((Employer))
    Staff((Staff))
    Admin((Admin))
    
    JobSeeker --> UC_Register
    JobSeeker --> UC_Login
    JobSeeker --> UC_ManageProfile
    JobSeeker --> UC_AddSkills
    JobSeeker --> UC_SetAvailability
    JobSeeker --> UC_SearchJobs
    JobSeeker --> UC_ViewJobDetails
    JobSeeker --> UC_ApplyJob
    JobSeeker --> UC_ViewApplications
    JobSeeker --> UC_CancelApplication
    JobSeeker --> UC_SubmitCCCD
    JobSeeker --> UC_RateEmployer
    JobSeeker --> UC_ViewNotifications
    JobSeeker --> UC_ReportContent
    
    Employer --> UC_Register
    Employer --> UC_Login
    Employer --> UC_CreateBusinessProfile
    Employer --> UC_PostJob
    Employer --> UC_PostFlashJob
    Employer --> UC_ManageJobs
    Employer --> UC_ViewCandidates
    Employer --> UC_AcceptCandidate
    Employer --> UC_RejectCandidate
    Employer --> UC_CompleteJob
    Employer --> UC_SubmitBusinessDocs
    Employer --> UC_Subscribe
    Employer --> UC_RateJobSeeker
    Employer --> UC_ViewNotifications
    Employer --> UC_ReportContent
    
    Staff --> UC_Login
    Staff --> UC_VerifyIdentity
    Staff --> UC_VerifyBusiness
    Staff --> UC_ViewReports
    Staff --> UC_ResolveReport
    Staff --> UC_FlagContent
    Staff --> UC_ViewNotifications
    
    Admin --> UC_Login
    Admin --> UC_ViewDashboard
    Admin --> UC_ManageUsers
    Admin --> UC_SuspendUser
    Admin --> UC_ManagePlans
    Admin --> UC_ManageFeatures
    Admin --> UC_ManageTemplates
    Admin --> UC_ViewAuditLogs
    Admin --> UC_ViewNotifications
```

---

## Job Seeker Use Cases (Detailed)

```mermaid
graph LR
    JobSeeker((Job Seeker))
    
    subgraph profile_mgmt [Profile Management]
        CreateProfile[Create Profile]
        EditProfile[Edit Profile]
        UploadAvatar[Upload Avatar]
        SetLocation[Set Base Location]
        ManageSkills[Manage Skills]
        SetAvailability[Set Weekly Availability]
    end
    
    subgraph job_search [Job Search & Apply]
        SearchJobs[Search Jobs by Location]
        FilterJobs[Filter by Category/Salary]
        ViewNearbyJobs[View Jobs on Map]
        ViewJobDetails[View Job Details]
        QuickApply[Quick Apply 1-Click]
    end
    
    subgraph application_mgmt [Application Management]
        ViewMyApps[View My Applications]
        TrackStatus[Track Application Status]
        CancelApp[Cancel Application]
        ViewEmployerResponse[View Employer Response]
    end
    
    subgraph verification [Identity Verification]
        SubmitCCCD[Submit CCCD Documents]
        UploadCCCDFront[Upload CCCD Front]
        UploadCCCDBack[Upload CCCD Back]
        UploadSelfie[Upload Live Selfie]
        TrackVerificationStatus[Track Verification Status]
    end
    
    subgraph reviews [Reviews & Rating]
        RateEmployer[Rate Employer]
        WriteReview[Write Review Comment]
        ViewMyReviews[View Reviews Received]
    end
    
    subgraph notifications [Notifications]
        ViewNotifications[View Notifications]
        ReceiveFlashJobAlert[Receive Flash Job Alerts]
        ReceiveAppUpdate[Receive Application Updates]
    end
    
    JobSeeker --> CreateProfile
    JobSeeker --> EditProfile
    JobSeeker --> UploadAvatar
    JobSeeker --> SetLocation
    JobSeeker --> ManageSkills
    JobSeeker --> SetAvailability
    
    JobSeeker --> SearchJobs
    JobSeeker --> FilterJobs
    JobSeeker --> ViewNearbyJobs
    JobSeeker --> ViewJobDetails
    JobSeeker --> QuickApply
    
    JobSeeker --> ViewMyApps
    JobSeeker --> TrackStatus
    JobSeeker --> CancelApp
    JobSeeker --> ViewEmployerResponse
    
    JobSeeker --> SubmitCCCD
    SubmitCCCD --> UploadCCCDFront
    SubmitCCCD --> UploadCCCDBack
    SubmitCCCD --> UploadSelfie
    JobSeeker --> TrackVerificationStatus
    
    JobSeeker --> RateEmployer
    RateEmployer --> WriteReview
    JobSeeker --> ViewMyReviews
    
    JobSeeker --> ViewNotifications
    JobSeeker --> ReceiveFlashJobAlert
    JobSeeker --> ReceiveAppUpdate
```

**Job Seeker Goals:**
1. Find part-time jobs near current location
2. Apply quickly without creating CV
3. Get verified to increase trust
4. Track application status
5. Rate employers after work completion

---

## Employer Use Cases (Detailed)

```mermaid
graph LR
    Employer((Employer))
    
    subgraph business_profile [Business Profile]
        CreateBusinessProfile[Create Business Profile]
        SelectLegalType[Select Legal Type]
        SetBusinessLocation[Set Business Location]
        AddBusinessInfo[Add Business Info]
    end
    
    subgraph job_posting [Job Posting]
        PostJob[Post Regular Job]
        PostFlashJob[Post Flash Job]
        SetJobDetails[Set Job Details]
        SetSalary[Set Salary Range]
        SelectRequiredSkills[Select Required Skills]
        UploadJobMedia[Upload Job Images]
    end
    
    subgraph job_mgmt [Job Management]
        ViewPostedJobs[View Posted Jobs]
        EditJob[Edit Job]
        CloseJob[Close Job]
        DeleteJob[Delete Job]
        ViewJobStats[View Job Statistics]
    end
    
    subgraph candidate_mgmt [Candidate Management]
        ViewApplicants[View Applicants]
        FilterBySkills[Filter by Skills]
        ViewApplicantProfile[View Applicant Profile]
        AcceptApplicant[Accept Applicant]
        RejectApplicant[Reject Applicant]
        ContactApplicant[Contact Applicant]
    end
    
    subgraph completion [Job Completion]
        MarkCompleted[Mark Job Completed]
        RateJobSeeker[Rate Job Seeker]
        WriteJobSeekerReview[Write Review]
    end
    
    subgraph verification [Business Verification]
        SubmitBusinessDocs[Submit Business Documents]
        UploadBusinessLicense[Upload Business License]
        UploadTaxCert[Upload Tax Certificate]
        AddRepresentative[Add Representative Info]
        TrackVerification[Track Verification Status]
    end
    
    subgraph subscription [Subscription]
        ViewPlans[View Subscription Plans]
        ComparePlans[Compare Plans]
        Subscribe[Subscribe to Plan]
        ViewUsage[View Usage Stats]
        UpgradePlan[Upgrade Plan]
    end
    
    Employer --> CreateBusinessProfile
    CreateBusinessProfile --> SelectLegalType
    CreateBusinessProfile --> SetBusinessLocation
    CreateBusinessProfile --> AddBusinessInfo
    
    Employer --> PostJob
    Employer --> PostFlashJob
    PostJob --> SetJobDetails
    PostJob --> SetSalary
    PostJob --> SelectRequiredSkills
    PostJob --> UploadJobMedia
    
    Employer --> ViewPostedJobs
    Employer --> EditJob
    Employer --> CloseJob
    Employer --> DeleteJob
    Employer --> ViewJobStats
    
    Employer --> ViewApplicants
    ViewApplicants --> FilterBySkills
    ViewApplicants --> ViewApplicantProfile
    Employer --> AcceptApplicant
    Employer --> RejectApplicant
    Employer --> ContactApplicant
    
    Employer --> MarkCompleted
    Employer --> RateJobSeeker
    RateJobSeeker --> WriteJobSeekerReview
    
    Employer --> SubmitBusinessDocs
    SubmitBusinessDocs --> UploadBusinessLicense
    SubmitBusinessDocs --> UploadTaxCert
    SubmitBusinessDocs --> AddRepresentative
    Employer --> TrackVerification
    
    Employer --> ViewPlans
    Employer --> ComparePlans
    Employer --> Subscribe
    Employer --> ViewUsage
    Employer --> UpgradePlan
```

**Employer Goals:**
1. Post jobs quickly and get applicants fast
2. Post flash jobs for urgent needs
3. View qualified applicants with verified status
4. Accept/reject applicants easily
5. Get verified to increase trust and visibility

---

## Staff Use Cases (Detailed)

```mermaid
graph LR
    Staff((Staff))
    
    subgraph identity_verification [Identity Verification]
        ViewCCCDQueue[View CCCD Queue]
        ReviewCCCDSubmission[Review CCCD Submission]
        ViewCCCDImages[View Uploaded Images]
        VerifyInfo[Verify Extracted Info]
        ApproveCCCD[Approve CCCD]
        RejectCCCD[Reject CCCD with Reason]
    end
    
    subgraph business_verification [Business Verification]
        ViewBusinessQueue[View Business Verification Queue]
        ReviewBusinessDocs[Review Business Documents]
        VerifyBusinessLicense[Verify Business License]
        VerifyRepresentative[Verify Representative Info]
        ApproveBusiness[Approve Business]
        RejectBusiness[Reject with Reason]
    end
    
    subgraph moderation [Content Moderation]
        ViewReportsQueue[View Reports Queue]
        ReviewReport[Review Report Details]
        ViewEvidence[View Evidence]
        InvestigateTarget[Investigate Reported Content]
        ResolveReport[Resolve Report]
        RejectReport[Reject Report]
        FlagUser[Flag User as Suspicious]
        FlagJob[Flag Job as Scam]
    end
    
    subgraph actions [Moderation Actions]
        WarnUser[Warn User]
        BlockJob[Block Job]
        RemoveContent[Remove Content]
        EscalateToAdmin[Escalate to Admin]
    end
    
    Staff --> ViewCCCDQueue
    Staff --> ReviewCCCDSubmission
    ReviewCCCDSubmission --> ViewCCCDImages
    ReviewCCCDSubmission --> VerifyInfo
    Staff --> ApproveCCCD
    Staff --> RejectCCCD
    
    Staff --> ViewBusinessQueue
    Staff --> ReviewBusinessDocs
    ReviewBusinessDocs --> VerifyBusinessLicense
    ReviewBusinessDocs --> VerifyRepresentative
    Staff --> ApproveBusiness
    Staff --> RejectBusiness
    
    Staff --> ViewReportsQueue
    Staff --> ReviewReport
    ReviewReport --> ViewEvidence
    ReviewReport --> InvestigateTarget
    Staff --> ResolveReport
    Staff --> RejectReport
    Staff --> FlagUser
    Staff --> FlagJob
    
    ResolveReport --> WarnUser
    ResolveReport --> BlockJob
    ResolveReport --> RemoveContent
    ResolveReport --> EscalateToAdmin
```

**Staff Goals:**
1. Verify CCCD submissions efficiently
2. Verify business documents accurately
3. Review and resolve user reports
4. Flag suspicious users/jobs
5. Maintain platform quality and safety

---

## Admin Use Cases (Detailed)

```mermaid
graph LR
    Admin((Admin))
    
    subgraph dashboard [System Dashboard]
        ViewDashboard[View System Dashboard]
        ViewUserStats[View User Statistics]
        ViewJobStats[View Job Statistics]
        ViewRevenueStats[View Revenue Stats]
        ViewAlerts[View System Alerts]
    end
    
    subgraph user_mgmt [User Management]
        ListAllUsers[List All Users]
        SearchUsers[Search Users]
        ViewUserDetails[View User Details]
        ViewUserActivity[View User Activity]
        SuspendUser[Suspend User]
        ReactivateUser[Reactivate User]
        DeleteUser[Delete User]
        ViewTrustScore[View Trust Score Details]
    end
    
    subgraph job_mgmt [Job Management]
        ListAllJobs[List All Jobs]
        ViewJobDetails[View Job Details]
        BlockJob[Block Job]
        RemoveJob[Remove Job]
        UnblockJob[Unblock Job]
        ViewSuspiciousJobs[View Suspicious Jobs]
    end
    
    subgraph subscription_mgmt [Subscription Management]
        ManagePlans[Manage Plans]
        CreatePlan[Create New Plan]
        EditPlan[Edit Plan]
        ActivatePlan[Activate Plan]
        DeactivatePlan[Deactivate Plan]
        SetPlanFeatures[Set Plan Features]
        ViewSubscriptions[View Active Subscriptions]
    end
    
    subgraph feature_mgmt [Feature Management]
        ManageFeatures[Manage Feature Definitions]
        CreateFeature[Create Feature]
        EditFeature[Edit Feature]
        DeactivateFeature[Deactivate Feature]
        ViewFeatureUsage[View Feature Usage]
    end
    
    subgraph template_mgmt [Notification Template Management]
        ManageTemplates[Manage Notification Templates]
        CreateTemplate[Create Template]
        EditTemplate[Edit Template]
        TestTemplate[Test Template Rendering]
        ActivateTemplate[Activate Template]
        DeactivateTemplate[Deactivate Template]
    end
    
    subgraph audit [Audit & Compliance]
        ViewAuditLogs[View Audit Logs]
        FilterAuditLogs[Filter Audit Logs]
        ExportAuditLogs[Export Audit Logs to CSV]
        InvestigateIncident[Investigate Incident]
    end
    
    Admin --> ViewDashboard
    ViewDashboard --> ViewUserStats
    ViewDashboard --> ViewJobStats
    ViewDashboard --> ViewRevenueStats
    ViewDashboard --> ViewAlerts
    
    Admin --> ListAllUsers
    Admin --> SearchUsers
    Admin --> ViewUserDetails
    ViewUserDetails --> ViewUserActivity
    ViewUserDetails --> ViewTrustScore
    Admin --> SuspendUser
    Admin --> ReactivateUser
    Admin --> DeleteUser
    
    Admin --> ListAllJobs
    Admin --> ViewJobDetails
    Admin --> BlockJob
    Admin --> RemoveJob
    Admin --> UnblockJob
    Admin --> ViewSuspiciousJobs
    
    Admin --> ManagePlans
    ManagePlans --> CreatePlan
    ManagePlans --> EditPlan
    ManagePlans --> ActivatePlan
    ManagePlans --> DeactivatePlan
    ManagePlans --> SetPlanFeatures
    Admin --> ViewSubscriptions
    
    Admin --> ManageFeatures
    ManageFeatures --> CreateFeature
    ManageFeatures --> EditFeature
    ManageFeatures --> DeactivateFeature
    Admin --> ViewFeatureUsage
    
    Admin --> ManageTemplates
    ManageTemplates --> CreateTemplate
    ManageTemplates --> EditTemplate
    ManageTemplates --> TestTemplate
    ManageTemplates --> ActivateTemplate
    ManageTemplates --> DeactivateTemplate
    
    Admin --> ViewAuditLogs
    ViewAuditLogs --> FilterAuditLogs
    ViewAuditLogs --> ExportAuditLogs
    Admin --> InvestigateIncident
```

**Admin Goals:**
1. Monitor system health and metrics
2. Manage users (suspend, delete)
3. Moderate jobs and content
4. Configure subscription plans and features
5. Customize notification templates
6. Investigate incidents via audit logs

---

## Use Case Relationships

```mermaid
graph TB
    UC_SearchJobs[Search Jobs]
    UC_ViewDetails[View Job Details]
    UC_Apply[Apply to Job]
    UC_AcceptApp[Accept Application]
    UC_Complete[Mark Completed]
    UC_Review[Rate & Review]
    
    UC_SubmitCCCD[Submit CCCD]
    UC_VerifyCCCD[Staff: Verify CCCD]
    UC_GetBadge[Receive Verified Badge]
    
    UC_PostFlashJob[Post Flash Job]
    UC_CheckLimit[Check Subscription Limit]
    UC_Subscribe[Subscribe to Plan]
    
    UC_Report[Report Content]
    UC_StaffReview[Staff: Review Report]
    UC_AdminAction[Admin: Take Action]
    
    UC_SearchJobs --> UC_ViewDetails
    UC_ViewDetails --> UC_Apply
    UC_Apply --> UC_AcceptApp
    UC_AcceptApp --> UC_Complete
    UC_Complete --> UC_Review
    
    UC_SubmitCCCD --> UC_VerifyCCCD
    UC_VerifyCCCD --> UC_GetBadge
    
    UC_PostFlashJob --> UC_CheckLimit
    UC_CheckLimit -.limit reached.-> UC_Subscribe
    
    UC_Report --> UC_StaffReview
    UC_StaffReview -.escalate.-> UC_AdminAction
```

---

## Use Case Priority Matrix

| Priority | Use Case | Actors | Complexity |
|----------|----------|--------|------------|
| **CRITICAL** | Register & Login | All | Low |
| **CRITICAL** | Post Job | Employer | Medium |
| **CRITICAL** | Search Jobs | Job Seeker | Medium |
| **CRITICAL** | Apply to Job | Job Seeker | Low |
| **CRITICAL** | View Applicants | Employer | Medium |
| **CRITICAL** | Accept/Reject Application | Employer | Medium |
| **HIGH** | Submit CCCD | Job Seeker | High |
| **HIGH** | Verify CCCD | Staff | High |
| **HIGH** | Submit Business Docs | Employer | High |
| **HIGH** | Verify Business | Staff | High |
| **HIGH** | Post Flash Job | Employer | Medium |
| **HIGH** | Subscribe to Plan | Employer | High |
| **MEDIUM** | Rate & Review | Both | Low |
| **MEDIUM** | View Reports | Staff | Medium |
| **MEDIUM** | Resolve Report | Staff | Medium |
| **MEDIUM** | Manage Plans | Admin | Medium |
| **LOW** | Manage Notification Templates | Admin | Low |
| **LOW** | View Audit Logs | Admin | Low |

---

## Summary

| Actor | Total Use Cases | Key Features |
|-------|----------------|--------------|
| **Job Seeker** | 15+ | Search, Apply, Verify Identity, Rate |
| **Employer** | 20+ | Post Job, Flash Job, Manage Applicants, Subscribe |
| **Staff** | 10+ | Verify Identity, Verify Business, Moderate |
| **Admin** | 15+ | System Management, Plans, Features, Audit |

**Total Use Cases:** 60+

**Next Steps:**
1. Define detailed use case specifications (preconditions, postconditions, flows)
2. Map use cases to functional requirements
3. Implement use cases as CQRS commands/queries

**Document Version:** 1.0  
**Last Updated:** January 5, 2026

