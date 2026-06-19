using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("Z_TPA_TCLDEC")]
public partial class Z_TPA_TCLDEC
{
    [Key]
    public int CLDEC { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DESCRIZIONE { get; set; }

    public double? PERC_DEC { get; set; }
}
