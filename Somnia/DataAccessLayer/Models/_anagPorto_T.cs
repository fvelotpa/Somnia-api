using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("_anagPorto_T")]
public partial class _anagPorto_T
{
    public double? an_conto { get; set; }

    [StringLength(255)]
    public string? RagSoc { get; set; }

    [StringLength(255)]
    public string? indirizzo { get; set; }

    public double? an_codese { get; set; }

    [StringLength(255)]
    public string? TipoSogIva { get; set; }

    [StringLength(255)]
    public string? an_porto { get; set; }

    [StringLength(255)]
    public string? tb_desport { get; set; }
}
