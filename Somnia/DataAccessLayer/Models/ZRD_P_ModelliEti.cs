using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ZRD_P_ModelliEti")]
public partial class ZRD_P_ModelliEti
{
    [Key]
    public int ID { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? Descrizione { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? ModelloEti { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? C1 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? C2 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? C3 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? C4 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? C5 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? C6 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? C7 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? C8 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? C9 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? C10 { get; set; }

    public int? CONTATORE { get; set; }

    public int? Lung { get; set; }
}
