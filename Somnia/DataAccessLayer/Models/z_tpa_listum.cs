using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class z_tpa_listum
{
    [StringLength(20)]
    [Unicode(false)]
    public string? codice { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? codice1 { get; set; }

    public double? prog { get; set; }
}
