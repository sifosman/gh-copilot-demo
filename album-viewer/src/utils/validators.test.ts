import {describe, it} from 'mocha';
import {expect} from 'chai';

import { validateDateFrench, validateGUID, validateIPv6 } from './validators';

describe('validateDateFrench', () => {
  it('parses a valid french date', () => {
    const date = '01/02/2019';
    const d = validateDateFrench(date);
    expect(d.getFullYear()).to.equal(2019);
    expect(d.getMonth()).to.equal(1);
    expect(d.getDate()).to.equal(1);
  });

  it('throws on invalid format', () => {
    expect(() => validateDateFrench('invalid')).to.throw();
  });
});

describe('validateGUID', () => {
  it('validates a GUID', () => {
    const g = '3f2504e0-4f89-11d3-9a0c-0305e82c3301';
    expect(validateGUID(g)).to.be.true;
  });

  it('rejects bad GUID', () => {
    expect(validateGUID('not-a-guid')).to.be.false;
  });
});

describe('validateIPv6', () => {
  it('accepts a short IPv6', () => {
    expect(validateIPv6('::1')).to.be.true;
  });

  it('rejects an invalid IPv6', () => {
    expect(validateIPv6('12345::6789')).to.be.false;
  });
});
