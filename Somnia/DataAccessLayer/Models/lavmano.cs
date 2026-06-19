using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Movimenti di Contabilità analitica
/// </summary>
[PrimaryKey("lcm_progr", "codditt")]
[Table("lavmano")]
[Index("lcm_codcope", Name = "lavmano_keycin")]
[Index("lcm_commeca", "lcm_subcommeca", "lcm_conto", "lcm_datreg", Name = "lavmano_pa_keysec")]
public partial class lavmano
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo (num registrazione, indipendente dalla data di registrazione)
    /// </summary>
    [Key]
    public int lcm_progr { get; set; }

    /// <summary>
    /// Esercizio competenza
    /// </summary>
    public short lcm_escomp { get; set; }

    /// <summary>
    /// Data registrazione (=data del timesheet)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime lcm_datreg { get; set; }

    /// <summary>
    /// Cod. conto CA (DIM)
    /// </summary>
    public int lcm_conto { get; set; }

    /// <summary>
    /// Cod. centro CA (DIM) (di norma è il destinatario, se tipocaca = &apos;A&apos;, è quello di origine)
    /// </summary>
    public short lcm_codcena { get; set; }

    /// <summary>
    /// Cod. Linea/prodotto (DIM)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string lcm_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa (DIM)
    /// </summary>
    public int lcm_commeca { get; set; }

    /// <summary>
    /// Sottocommessa &apos; obsoleto (deve sparire)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string lcm_subcommeca { get; set; } = null!;

    /// <summary>
    /// cod. wbs (DIM)
    /// </summary>
    public int lcm_idwbs { get; set; }

    /// <summary>
    /// cod. divisione (DIM)
    /// </summary>
    public short lcm_coddivi { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio (DIM)
    /// </summary>
    public int lcm_codstab { get; set; }

    /// <summary>
    /// Cod. centro CA destinatario (nelle sole assegnazioni da centro a centro) (richiesto div da zero, se tipo causale ca = &apos;A&apos;
    /// </summary>
    public short lcm_codcenad { get; set; }

    /// <summary>
    /// Unità di misura (HR./MIN/GG.)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string lcm_unmis { get; set; } = null!;

    /// <summary>
    /// E&apos; uno storno ?  (ereditato da tabcaca.tb_isstorno )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lcm_isstorno { get; set; } = null!;

    /// <summary>
    /// Quantità DA in formato hh,dd (per le somme)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lcm_quantda { get; set; }

    /// <summary>
    /// Importo DA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lcm_importoda { get; set; }

    /// <summary>
    /// Data Documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? lcm_datdoc { get; set; }

    /// <summary>
    /// Numero Documento
    /// </summary>
    public int lcm_numdoc { get; set; }

    /// <summary>
    /// Alfa documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string lcm_alfdoc { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? lcm_note { get; set; }

    /// <summary>
    /// Codice Operaio
    /// </summary>
    public short lcm_codcope { get; set; }

    /// <summary>
    /// Cod. Lavorazione
    /// </summary>
    public short lcm_codlavo { get; set; }

    /// <summary>
    /// Dalle ore (hh,mm)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lcm_daore { get; set; }

    /// <summary>
    /// Alle ore (hh,mm)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lcm_aore { get; set; }

    /// <summary>
    /// Quantità DA in formato hh,mm (quello inputato a video)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lcm_quanthhmm { get; set; }

    /// <summary>
    /// Registrazione Integrativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lcm_integr { get; set; } = null!;

    /// <summary>
    /// causale CA
    /// </summary>
    public short lcm_codcaca { get; set; }

    /// <summary>
    /// Tipo ore manod. (N=Normali, S=Straord, F=Fest, O=Notturni, G=nott./Festivi, H=ferie I=infortuni  M=malatt P=permessi X=extra-straord Y=str.fest  Q=nott.30 T=straord.25 U=straord.nott.50 V=straord nott.fest75)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lcm_tipore { get; set; } = null!;

    /// <summary>
    /// id della richiesta di assegnazione da centro a centro o da centro a commessa ecc.(nelle sole assegnazioni da centro a centro)
    /// </summary>
    public int lcm_qlprogr { get; set; }

    /// <summary>
    /// Cod. prodotto/articolo (DIM)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string lcm_codart { get; set; } = null!;

    /// <summary>
    /// fase prodotto/articolo (DIM sub a sopra)
    /// </summary>
    public short lcm_fase { get; set; }

    /// <summary>
    /// cod. cliente (DIM)
    /// </summary>
    public int lcm_codcli { get; set; }

    /// <summary>
    /// Saldo task commessa C/S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lcm_pmsalcon { get; set; } = null!;

    /// <summary>
    /// Qta disimpegnata su commessa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lcm_pmqtadis { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lcm_pmvaldis { get; set; }

    /// <summary>
    /// id attconscd collegato
    /// </summary>
    public int lcm_codattc { get; set; }
}
