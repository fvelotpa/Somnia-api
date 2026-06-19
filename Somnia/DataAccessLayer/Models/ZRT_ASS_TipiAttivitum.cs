using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ID")]
public partial class ZRT_ASS_TipiAttivitum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int ID { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string DescTipoAttivita { get; set; } = null!;

    public int? StatoTicket { get; set; }

    public int? SatoAtt { get; set; }

    public int? FlagAllert { get; set; }

    public int? GeneraMail { get; set; }

    public int? MailSilente { get; set; }
}
