using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("_impforresa")]
public partial class _impforresa
{
    [StringLength(255)]
    public string? codditt { get; set; }

    public double? Conto { get; set; }

    [StringLength(255)]
    public string? RagSoc { get; set; }

    [StringLength(255)]
    public string? CodProto { get; set; }

    [StringLength(255)]
    public string? DesPorto { get; set; }

    [StringLength(255)]
    public string? CodNewPorto { get; set; }

    [Column("Desc#New porto")]
    [StringLength(255)]
    public string? Desc_New_porto { get; set; }
}
