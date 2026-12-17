import { Service } from '@angular/core';

@Service()
export class PolicyData {

    policies = [
        {
            policyId: 1001,
            policyType: 'Health Insurance',
            description: 'Covers medical expenses for illnesses and injuries',
            coverage: 'Inpatient and outpatient medical expenses'

        },
        {
            policyId: 1002,
            policyType: 'Life Insurance',
            description: 'Provides financial protection to beneficiaries upon the policyholder\'s death',
            coverage: 'Death benefit'
        },
        {
            policyId: 1003,
            policyType: 'Vehicle Insurance',
            description: 'Covers damages to vehicles and third-party liabilities',
            coverage: 'Collision, comprehensive, and liability coverage'
        },
        {
            policyId: 1004,
            policyType: 'Travel Insurance',
            description: 'Covers unexpected events during travel',
            coverage: 'Trip cancellation, medical emergencies, lost luggage'
        },
        {
            policyId: 1005,
            policyType: 'Home Insurance',
            description: 'Protects against damages to the home and its contents',
            coverage: 'Fire, theft, natural disasters'
        },
        {
            policyId: 1006,
            policyType: 'Personal Accident Insurance',
            description: 'Provides financial support in case of accidental injuries',
            coverage: 'Accidental death and disability'
        }
    ];
}
